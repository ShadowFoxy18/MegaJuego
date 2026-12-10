using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

[Serializable]
public class InteractionActorEvent : UnityEvent<GameObject> { }

/// <summary>
/// Núcleo universal de interacción. Lleva la cuenta de qué actores están dentro,
/// el bloqueo "hasta salir" y los eventos. No sabe nada de física: un
/// <see cref="InteractionDetector"/> (2D o 3D) en el mismo GameObject le avisa de
/// los contactos. Sustituye a InteractionSensor2D conservando sus campos
/// serializados (actorTag, onActorEntered, onActorStayed, onActorExited).
/// </summary>
[DisallowMultipleComponent]
public class InteractionSensor : MonoBehaviour
{
    [SerializeField] private string actorTag = "Player";
    [SerializeField] private InteractionActorEvent onActorEntered = new InteractionActorEvent();
    [SerializeField] private InteractionActorEvent onActorStayed = new InteractionActorEvent();
    [SerializeField] private InteractionActorEvent onActorExited = new InteractionActorEvent();

    private sealed class ActorState
    {
        public readonly HashSet<UnityEngine.Object> Contacts = new HashSet<UnityEngine.Object>();
        public bool Inside;
        public bool Blocked;
        public int LastStayFrame = -1;
    }

    private static bool warnedAutoDetector;

    private readonly Dictionary<GameObject, ActorState> actors = new Dictionary<GameObject, ActorState>();
    private readonly List<GameObject> scratch = new List<GameObject>();

    // ---------- Consulta ----------

    /// <summary>Verdadero si el actor está dentro y no está bloqueado hasta salir.</summary>
    public bool IsInside(GameObject actor)
    {
        return actor != null && actors.TryGetValue(actor, out ActorState state) && state.Inside;
    }

    /// <summary>Número de actores dentro ahora mismo.</summary>
    public int ActorCount
    {
        get
        {
            int count = 0;
            foreach (ActorState state in actors.Values)
                if (state.Inside) count++;
            return count;
        }
    }

    // ---------- Suscripción desde código ----------

    public void AddActorEnteredListener(UnityAction<GameObject> listener) { onActorEntered.AddListener(listener); }
    public void RemoveActorEnteredListener(UnityAction<GameObject> listener) { onActorEntered.RemoveListener(listener); }
    public void AddActorStayedListener(UnityAction<GameObject> listener) { onActorStayed.AddListener(listener); }
    public void RemoveActorStayedListener(UnityAction<GameObject> listener) { onActorStayed.RemoveListener(listener); }
    public void AddActorExitedListener(UnityAction<GameObject> listener) { onActorExited.AddListener(listener); }
    public void RemoveActorExitedListener(UnityAction<GameObject> listener) { onActorExited.RemoveListener(listener); }

    // ---------- API para los detectores (2D / 3D) ----------

    /// <summary>
    /// Devuelve el actor al que pertenece un contacto, o null si no lleva la etiqueta.
    /// <paramref name="attachedBodyObject"/> es el GameObject del Rigidbody asociado (puede ser null).
    /// </summary>
    public GameObject ResolveActor(GameObject attachedBodyObject, Transform colliderTransform)
    {
        GameObject root = colliderTransform.root.gameObject;
        GameObject candidate = attachedBodyObject != null ? attachedBodyObject : root;
        if (candidate.CompareTag(actorTag))
            return candidate;

        return root.CompareTag(actorTag) ? root : null;
    }

    public void ReportEnter(UnityEngine.Object contact, GameObject actor)
    {
        if (contact == null || actor == null) return;

        if (!actors.TryGetValue(actor, out ActorState state))
        {
            state = new ActorState();
            actors.Add(actor, state);
        }

        if (!state.Contacts.Add(contact) || state.Blocked) return;

        if (!state.Inside)
        {
            state.Inside = true;
            onActorEntered.Invoke(actor);
        }
    }

    public void ReportStay(UnityEngine.Object contact, GameObject actor)
    {
        if (actor == null || !actors.TryGetValue(actor, out ActorState state)) return;
        if (!state.Inside || state.LastStayFrame == Time.frameCount) return;

        state.LastStayFrame = Time.frameCount;
        onActorStayed.Invoke(actor);
    }

    public void ReportExit(UnityEngine.Object contact, GameObject actor)
    {
        if (contact == null || actor == null) return;
        if (!actors.TryGetValue(actor, out ActorState state) || !state.Contacts.Remove(contact)) return;

        if (state.Contacts.Count == 0)
            FinishExit(actor, state);
    }

    /// <summary>
    /// Ignora a este actor hasta que todos sus contactos salgan del área. Si estaba dentro,
    /// se emite la salida. Sirve para evitar bucles al llegar a un teletransporte gemelo.
    /// </summary>
    public void BlockActorUntilExit(GameObject actor)
    {
        if (actor == null) return;

        if (!actors.TryGetValue(actor, out ActorState state))
        {
            state = new ActorState();
            actors.Add(actor, state);
        }

        if (state.Blocked) return;
        state.Blocked = true;

        if (state.Inside)
        {
            state.Inside = false;
            state.LastStayFrame = -1;
            onActorExited.Invoke(actor);
        }
    }

    // ---------- Ciclo de vida ----------

    private void Awake()
    {
        EnsureDetector();
    }

    private void FixedUpdate()
    {
        if (actors.Count > 0) Prune();
    }

    private void OnDisable()
    {
        scratch.Clear();
        foreach (KeyValuePair<GameObject, ActorState> pair in actors)
            if (pair.Value.Inside && pair.Key != null)
                scratch.Add(pair.Key);

        actors.Clear();
        for (int i = 0; i < scratch.Count; i++)
            onActorExited.Invoke(scratch[i]);
    }

    // ---------- Internos ----------

    private void FinishExit(GameObject actor, ActorState state)
    {
        actors.Remove(actor);
        if (!state.Inside) return; // estaba bloqueado: se desbloquea sin evento

        state.Inside = false;
        state.LastStayFrame = -1;
        onActorExited.Invoke(actor);
    }

    /// <summary>Limpia actores o colliders destruidos sin haber enviado su salida.</summary>
    private void Prune()
    {
        scratch.Clear();
        scratch.AddRange(actors.Keys);

        for (int i = 0; i < scratch.Count; i++)
        {
            GameObject actor = scratch[i];
            ActorState state = actors[actor];

            if (actor == null)
            {
                actors.Remove(actor);
                continue;
            }

            int removed = state.Contacts.RemoveWhere(contact => contact == null);
            if (removed > 0 && state.Contacts.Count == 0)
                FinishExit(actor, state);
        }
    }

    /// <summary>
    /// Compatibilidad: si el objeto solo tiene un collider (p. ej. la salida de piso), crea un
    /// detector que lo respeta tal cual, sin modificarlo.
    /// </summary>
    private void EnsureDetector()
    {
        if (GetComponent<InteractionDetector>() != null) return;

        if (GetComponent<Collider2D>() != null)
            InteractionDetector2D.AdoptExistingCollider(gameObject);
        else if (GetComponent<Collider>() != null)
            InteractionDetector3D.AdoptExistingCollider(gameObject);
        else
        {
            Debug.LogError("InteractionSensor necesita un InteractionDetector2D o 3D (o un collider trigger).", this);
            return;
        }

        if (!warnedAutoDetector)
        {
            warnedAutoDetector = true;
            Debug.LogWarning("InteractionSensor sin detector: se añadió uno automático sobre el collider existente. " +
                             "Añade un InteractionDetector2D/3D al prefab para quitar este aviso.", this);
        }
    }
}

using UnityEngine;

public abstract class EnemyBrain : ITurnAgent
{
    public TurnAction DecideAction(BattleContext context)
    {
        string target = SelectTarget(context);
        TurnAction decision = BuildAction(target, context);

        if (context.director != null && context.director.DebugMode)
            Debug.Log($"[Combate] IA '{context.selfNickname}' propone {decision.type} contra '{decision.targetNickname}'.",
                context.director);

        return decision;
    }

    // OBLIGATORIO: cada tipo de enemigo decide de su propia forma a quién apuntar
    protected abstract string SelectTarget(BattleContext context);


    protected virtual TurnAction BuildAction(string target, BattleContext context)
    {
        return new TurnAction { type = ActionType.Attack, targetNickname = target, skill = null };
    }
}

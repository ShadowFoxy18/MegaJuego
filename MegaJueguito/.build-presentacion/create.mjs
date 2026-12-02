import fs from 'node:fs/promises';
import path from 'node:path';
import { Presentation, PresentationFile } from '@oai/artifact-tool';
const OUT = 'D:/projecto de grupo/MegaJuego/MegaJueguito/Archivos adicionales/Informes';
const BUILD = 'D:/projecto de grupo/MegaJuego/MegaJueguito/.build-presentacion';
const pptxPath = path.join(BUILD, 'Valoracion_Aetherion_borrador.pptx');
const W=1280,H=720;
const C={bg:'#101927',panel:'#1A2939',panel2:'#213449',white:'#F4F3EF',muted:'#B8C5CF',gold:'#E8B866',cyan:'#6FC9C5',red:'#F07A70',line:'#3A4B5D',green:'#9BC7A5'};
const font='Aptos';
const p=Presentation.create({slideSize:{width:W,height:H}});
function box(s,x,y,w,h,color,round=false){return s.shapes.add({geometry:round?'roundRect':'rect',position:{left:x,top:y,width:w,height:h},fill:color,line:{style:'solid',fill:'none',width:0}})}
function txt(s,text,x,y,w,h,size,color=C.white,bold=false,opts={}){const sh=s.shapes.add({geometry:'textbox',position:{left:x,top:y,width:w,height:h},fill:'none',line:{style:'solid',fill:'none',width:0}});sh.text=text;sh.text.style={fontFamily:font,fontSize:`${size}pt`,color,bold,verticalAlignment:'middle',wrap:true,...opts};return sh}
function base(title,kicker='VALORACIÓN GLOBAL',sub='Aetherion: The Ethereal Tower'){
 const s=p.slides.add();s.background.fill=C.bg;
 box(s,54,47,5,33,C.gold); txt(s,kicker,74,48,650,24,11,C.gold,true);
 txt(s,title,54,91,1160,58,30,C.white,true);
 box(s,54,660,1172,1,C.line); txt(s,sub+'  ·  28 NOV 2026',54,670,750,20,9,C.muted);
 return s;
}
function label(s,t,x,y,color=C.gold){txt(s,t.toUpperCase(),x,y,350,20,10,color,true)}
function bullet(s,t,x,y,w,size=16,color=C.white){txt(s,'•',x,y,18,28,size,C.gold,true);txt(s,t,x+23,y,w-23,50,size,color,false,{verticalAlignment:'top'});}
// 1 Cover
{
 const s=p.slides.add();s.background.fill=C.bg;
 box(s,0,0,18,H,C.gold); txt(s,'VALORACIÓN GLOBAL · 28 NOVIEMBRE 2026',68,78,720,30,12,C.gold,true);
 txt(s,'Aetherion',68,166,740,90,52,C.white,true); txt(s,'The Ethereal Tower',68,250,850,62,34,C.cyan,false);
 box(s,70,350,3,118,C.gold); txt(s,'La identidad táctica está clara.\nEl reto es convertirla en un ciclo jugable.',96,349,650,120,23,C.white,false,{verticalAlignment:'top'});
 txt(s,'Diagnóstico estático de diseño, documentación y estructura Unity',68,592,930,28,14,C.muted,false);
 txt(s,'MEGAJUEGO',68,658,400,18,10,C.gold,true);
}
// 2 Executive conclusion
{
 const s=base('El diseño va por delante del juego ejecutable');
 txt(s,'La propuesta ya tiene un centro reconocible: coordinar tres roles para crear y aprovechar ventanas tácticas.',54,174,1110,72,23,C.white,true);
 const cols=[['IDENTIDAD','Trío complementario, preparación elemental y lectura del enemigo.',C.cyan],['DISEÑO','Amplio material de sistemas, reglas y herramientas de balance.',C.gold],['IMPLEMENTACIÓN','Prototipos y datos iniciales, todavía sin un recorrido jugable conectado.',C.red]];
 cols.forEach((a,i)=>{const x=54+i*390;box(s,x,300,350,4,a[2]);txt(s,a[0],x,324,330,24,12,a[2],true);txt(s,a[1],x,362,330,112,19,C.white,false,{verticalAlignment:'top'});});
 box(s,54,518,1170,82,C.panel);txt(s,'HALLAZGO TÉCNICO URGENTE',76,532,330,22,11,C.red,true);txt(s,'La build apunta a SampleScene.unity, una ruta que no existe. Las cuatro escenas de trabajo no figuran en la configuración.',76,560,1110,34,15,C.white);
}
// 3 identity
{
 const s=base('El trío ofrece una base táctica diferenciada');
 const roles=[['KAEL','Guerrero','Daño bruto y explotación de ventanas de debilidad.','Remata la oportunidad',C.red],['SYLVAINE','Maga','Aplica elementos y prepara reacciones; poco daño directo.','Crea la oportunidad',C.cyan],['CASSIAN','Bardo','Protege y amplifica al grupo mediante Éter.','Hace rendir al equipo',C.gold]];
 roles.forEach((r,i)=>{let x=54+i*390;txt(s,r[0],x,198,350,31,23,r[4],true);txt(s,r[1],x,234,350,25,13,C.muted,true);box(s,x,278,2,169,r[4]);txt(s,r[2],x+22,280,312,84,18,C.white,false,{verticalAlignment:'top'});label(s,'Aporte al equipo',x+22,390,r[4]);txt(s,r[3],x+22,420,312,44,16,C.white,true);});
 box(s,54,520,1170,64,C.panel);txt(s,'Prueba de diseño sugerida: resistencia enemiga → aplicación elemental → ventana PEN → golpe de Kael.',74,536,1120,32,16,C.white,true);
}
// 4 tower loop
{
 const s=base('La torre promete rutas persistentes por intento');
 const steps=[['01','Elegir puerta','Pistas para decidir la ruta'],['02','Explorar','Salas visitadas conservan estado'],['03','Superar el piso','Minijefe abre paso al jefe'],['04','Reiniciar','Nuevo intento: cambia el tipo de mapa']];
 steps.forEach((a,i)=>{let x=54+i*292;txt(s,a[0],x,215,72,42,25,C.gold,true);box(s,x,271,2,88,C.cyan);txt(s,a[1],x+17,270,240,30,18,C.white,true);txt(s,a[2],x+17,310,238,67,14,C.muted,false,{verticalAlignment:'top'});if(i<3){box(s,x+246,289,30,2,C.line);}});
 label(s,'Tres salidas distintas',54,436,C.cyan);
 const outs=[['Retroceder','Mapa y salas se conservan'],['Pausar','Guardar regreso; peaje aún por definir'],['Abandonar / perder','Se pierde la subida; XP permanente se conserva']];
 outs.forEach((a,i)=>{let x=54+i*390;txt(s,a[0],x,474,360,26,16,C.white,true);txt(s,a[1],x,510,350,58,14,C.muted,false,{verticalAlignment:'top'});});
 txt(s,'Reglas de diseño descritas; generación, persistencia y contenido de salas aún no están integrados.',54,603,1125,26,12,C.gold,false);
}
// 5 combat
{
 const s=base('El combate tiene estructura, pero no resuelve una pelea');
 const left=[['Cola AV','Ordena turnos; faltan acciones reales y velocidad dinámica.'],['Director','Registra equipos y oleadas; las decisiones se escriben en consola.'],['Daño','Hay factores base, aún no equivalentes a la fórmula completa.']];
 left.forEach((a,i)=>{let y=190+i*116;txt(s,a[0],58,y,230,30,18,C.cyan,true);txt(s,a[1],280,y,510,62,16,C.white,false,{verticalAlignment:'top'});box(s,58,y+77,730,1,C.line);});
 label(s,'Ciclo mínimo que falta',850,196,C.gold);
 const chain=['Elegir acción','Aplicar efecto','Cerrar turno','Victoria / derrota','Recompensa y regreso'];
 chain.forEach((t,i)=>{let y=235+i*68;box(s,850,y,354,48,i===0?C.panel2:C.panel);txt(s,t,870,y+7,310,32,16,C.white,i===0);if(i<chain.length-1)box(s,1024,y+48,2,20,C.gold);});
 txt(s,'Hito de validación: una batalla jugable conectada con la sala que la inició.',58,586,1130,34,18,C.gold,true);
}
// 6 technical foundations
{
 const s=base('Los cimientos técnicos son parciales');
 const items=[['49','archivos C# propios'],['4','escenas de trabajo'],['8','assets .asset iniciales'],['7','artefactos HTML / Excel']];
 items.forEach((a,i)=>{let x=54+i*292;txt(s,a[0],x,194,260,70,42,C.gold,true);txt(s,a[1],x,268,260,34,14,C.muted,false);});
 box(s,54,342,1170,1,C.line);
 const pairs=[['Mazmorra','Generador antiguo limitado; catálogo WFC sin solver.'],['Datos','Base ScriptableObjects; faltan perfiles representativos.'],['Economía','Objetos descritos; sin inventario ni moneda funcionales.'],['Diálogo','Localización parcial; flujo de conversación pendiente.']];
 pairs.forEach((a,i)=>{const col=i%2,row=Math.floor(i/2),x=54+col*590,y=378+row*106;txt(s,a[0],x,y,170,28,16,C.cyan,true);txt(s,a[1],x+174,y,380,58,15,C.white,false,{verticalAlignment:'top'});});
 txt(s,'Cantidad de archivos o paquetes no equivale a sistemas integrados.',54,604,1120,24,12,C.muted,false);
}
// 7 maturity bars
{
 const s=base('Madurez estimada: fuerte en concepto, inicial en integración');
 txt(s,'Escala cualitativa del informe: 0 = no existe · 4 = probado y estable',54,160,1120,26,13,C.muted);
 const rows=[['Identidad y roles',3],['Diseño elemental',2.5],['Cola AV',2],['Combate completo',1],['Generación de mapa',1],['Bucle de torre',0.5],['Build y verificación',0]];
 rows.forEach((a,i)=>{const y=211+i*55;txt(s,a[0],58,y,280,26,15,C.white);box(s,365,y+7,620,13,C.panel2);if(a[1]>0)box(s,365,y+7,620*a[1]/4,13,a[1]>=2.5?C.cyan:C.gold);txt(s,`${a[1]} / 4`,1010,y,150,25,15,a[1]>=2.5?C.cyan:C.gold,true);});
 txt(s,'Las notas representan madurez de cada dominio, no un porcentaje global de avance.',54,610,1130,24,12,C.muted);
}
// 8 risk and rules
{
 const s=base('Los riesgos principales están en la conexión y la coherencia');
 const risks=[['Reglas duplicadas','Fórmulas y estados aparecen en documentos y artefactos con diferencias.'],['Diseño sin prueba','Reacciones, acciones y rutas aún no se validan en una experiencia completa.'],['Persistencia ambigua','Pausar, retroceder y abandonar necesitan operaciones distintas.'],['Balance prematuro','Las herramientas no modelan todavía turnos, armas y disponibilidad real.']];
 risks.forEach((r,i)=>{const col=i%2,row=Math.floor(i/2),x=54+col*588,y=190+row*172;txt(s,String(i+1).padStart(2,'0'),x,y,55,34,18,C.gold,true);txt(s,r[0],x+60,y,450,30,18,C.white,true);txt(s,r[1],x+60,y+44,445,70,15,C.muted,false,{verticalAlignment:'top'});box(s,x+60,y+133,445,1,C.line);});
 txt(s,'Convención documental recomendada: Acordado · Provisional · Pendiente · Por comprobar · Histórico',54,570,1160,42,14,C.cyan,true);
}
// 9 priorities
{
 const s=base('Orden sugerido para llegar a una primera experiencia');
 const phases=[['1','Desbloquear build','Escena válida; abrir Unity y registrar errores'],['2','Batalla mínima','Tres aliados, enemigo, turnos, acciones y resultado'],['3','Unificar daño','Misma fórmula en documento, hoja y código'],['4','Un piso persistente','Rutas, salas, jefe y regreso sin regenerar'],['5','Una reacción','Resolverla de extremo a extremo y medirla'],['6–7','Ampliar y probar','Progresión, inventario, diálogo y jugadores nuevos']];
 phases.forEach((a,i)=>{const col=i%2,row=Math.floor(i/2),x=54+col*588,y=185+row*142;txt(s,a[0],x,y,58,38,22,C.gold,true);txt(s,a[1],x+62,y,440,28,17,C.white,true);txt(s,a[2],x+62,y+38,450,52,14,C.muted,false,{verticalAlignment:'top'});});
 txt(s,'Son recomendaciones del análisis; no constan como decisiones aprobadas por el equipo.',54,610,1150,24,12,C.gold,false);
}
// 10 methodology
{
 const s=base('Alcance y límites de esta valoración');
 txt(s,'Qué se revisó',54,190,500,28,18,C.cyan,true);
 bullet(s,'GDD, informes, documentación de trabajo y artefactos de balance.',54,234,540,15);
 bullet(s,'Scripts, datos, escenas, configuración de build y estructura del proyecto Unity.',54,298,540,15);
 bullet(s,'La skill Sakurai se usó como lente fan-made, no como estándar oficial.',54,362,540,15);
 txt(s,'Qué no se comprobó',656,190,540,28,18,C.gold,true);
 bullet(s,'No se abrió Unity ni se entró en Play Mode.',656,234,540,15);
 bullet(s,'No se generó una build, no se recalcularon hojas y no se ejecutaron pruebas.',656,298,540,15);
 bullet(s,'El análisis es estático; “funciona” describe la estructura de código leída.',656,362,540,15);
 box(s,54,494,1170,81,C.panel);txt(s,'La carpeta personal indicada por el informe quedó fuera del análisis.',76,518,1110,34,16,C.white,true);
}
// 11 conclusion
{
 const s=base('El siguiente hito es una sala que cierre el ciclo');
 txt(s,'Entrar',70,222,180,40,24,C.white,true); txt(s,'→',260,220,65,40,26,C.gold,true);txt(s,'combatir',340,222,220,40,24,C.white,true);txt(s,'→',572,220,65,40,26,C.gold,true);txt(s,'coordinar',650,222,220,40,24,C.white,true);txt(s,'→',872,220,65,40,26,C.gold,true);txt(s,'ganar',952,222,170,40,24,C.white,true);
 txt(s,'Provocar una reacción, recibir una recompensa y volver al mismo mapa persistente.',70,308,1070,52,21,C.cyan,true);
 box(s,70,416,3,104,C.gold);txt(s,'La premisa táctica merece prototiparse. La prioridad es probarla en juego antes de ampliar el catálogo de sistemas.',96,417,1030,100,20,C.white,false,{verticalAlignment:'top'});
 txt(s,'Diagnóstico estático · 28 de noviembre de 2026',70,610,900,25,13,C.muted);
}
await fs.mkdir(BUILD,{recursive:true});
for(let i=0;i<p.slides.items.length;i++){const png=await p.export({slide:p.slides.items[i],format:'png',scale:1});await fs.writeFile(path.join(BUILD,`slide-${String(i+1).padStart(2,'0')}.png`),new Uint8Array(await png.arrayBuffer()));}
const pptx=await PresentationFile.exportPptx(p);await pptx.save(pptxPath);
console.log(JSON.stringify({pptxPath,slides:p.slides.items.length}));


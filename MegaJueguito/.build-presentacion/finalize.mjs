import path from 'node:path';
import { pathToFileURL } from 'node:url';
const skillDir='C:/Users/Alumnado 3D/.codex/plugins/cache/openai-primary-runtime/presentations/26.1123.11515/skills/presentations';
const workspaceDir='D:/projecto de grupo/MegaJuego/MegaJueguito';
const candidatePath=path.join(workspaceDir,'.build-presentacion/Valoracion_Aetherion_borrador.pptx');
const finalPath=path.join(workspaceDir,'Archivos adicionales/Informes/Valoracion_Aetherion_The_Ethereal_Tower.pptx');
const {finalizePresentation}=await import(pathToFileURL(path.join(skillDir,'container_tools/artifact_tool_utils.mjs')).href);
const result=await finalizePresentation({workspaceDir,candidatePath,finalPath,pythonExecutable:'C:/Program Files/WindowsApps/OpenAI.CodexPrimaryRuntime.v26-1123-915-0_26.1123.915.0_x64__3k8sg7r9htsxt/dependencies/python/python.exe',integrityValidatorPath:path.join(skillDir,'container_tools/inspect_presentation_package_integrity.py'),layoutValidatorPath:path.join(skillDir,'container_tools/inspect_presentation_layout_geometry.py'),layoutArgs:['--expected-slide-size-emu','12192000,6858000','--validate-bullet-geometry','--validate-heading-fit'],requiredNativeTableOwnerSlides:[],requiredNativeChartOwnerSlides:[],explicitTotalSlideCount:11,fontPolicy:{basis:'design',families:['Arial']},verifyArtifactToolImport:true,receiptPath:path.join(workspaceDir,'.build-presentacion/validation.json')});
console.log(JSON.stringify(result));


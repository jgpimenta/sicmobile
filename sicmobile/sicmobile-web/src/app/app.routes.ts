import { Routes } from '@angular/router';
import { CallbackComponent } from './features/autenticacao/callback.component';
import { HomeComponent } from './features/home/home.component';
import { LoginComponent } from './features/login/login.component';
import { CriarChecklistComponent } from './features/checklist/criar-checklist.component';
import { MinhasTarefasComponent } from './features/tarefas/minhas-tarefas.component';
import { ExecutarChecklistComponent } from './features/tarefas/executar-checklist.component';
import { AvaliacoesComponent } from './features/avaliacao/avaliacoes.component';
import { AvaliarChecklistComponent } from './features/avaliacao/avaliar-checklist.component';
import { UsuariosComponent } from './features/usuarios/usuarios.component';
import { EditarUsuarioComponent } from './features/usuarios/editar-usuario.component';
import { authGuard } from './core/auth/auth.guard';
import { gestaoGuard } from './core/auth/gestao.guard';

export const routes: Routes = [
  { path: 'login', component: LoginComponent },
  { path: 'autenticacao/callback', component: CallbackComponent },
  { path: '', component: HomeComponent, canActivate: [authGuard] },
  { path: 'checklists/novo', component: CriarChecklistComponent, canActivate: [authGuard, gestaoGuard] },
  { path: 'checklists/:id/editar', component: CriarChecklistComponent, canActivate: [authGuard, gestaoGuard] },
  { path: 'tarefas', component: MinhasTarefasComponent, canActivate: [authGuard] },
  { path: 'tarefas/:id', component: ExecutarChecklistComponent, canActivate: [authGuard] },
  { path: 'avaliacoes', component: AvaliacoesComponent, canActivate: [authGuard, gestaoGuard] },
  { path: 'avaliacoes/:id', component: AvaliarChecklistComponent, canActivate: [authGuard, gestaoGuard] },
  { path: 'usuarios', component: UsuariosComponent, canActivate: [authGuard, gestaoGuard] },
  { path: 'usuarios/novo', component: EditarUsuarioComponent, canActivate: [authGuard, gestaoGuard] },
  { path: 'usuarios/:id', component: EditarUsuarioComponent, canActivate: [authGuard, gestaoGuard] },
  { path: '**', redirectTo: '' }
];
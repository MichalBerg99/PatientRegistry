import { Component, inject, signal } from '@angular/core';
import { Router } from '@angular/router';
import { form, FormField, required, submit } from '@angular/forms/signals';
import { AuthService } from '../auth/auth.service';

@Component({
  selector: 'app-login',
  imports: [FormField],
  templateUrl: './login.html',
})
export class Login {
  private readonly auth = inject(AuthService);
  private readonly router = inject(Router);

  protected readonly loginModel = signal({ username: '', password: '' });
  protected readonly loginForm = form(this.loginModel, (path) => {
    required(path.username, { message: 'Brukernavn er påkrevd' });
    required(path.password, { message: 'Passord er påkrevd' });
  });

  protected readonly error = signal<string | null>(null);
  protected readonly loading = signal(false);

  protected async onSubmit(event: Event) {
    event.preventDefault();
    this.error.set(null);

    await submit(this.loginForm, async (f) => {
      this.loading.set(true);
      const { username, password } = f().value();
      this.auth.login(username, password).subscribe({
        next: () => this.router.navigate(['/patients']),
        error: (e) => {
          this.error.set(e.status === 401 ? 'Feil brukernavn eller passord' : 'Noe gikk galt');
          this.loading.set(false);
        },
      });
    });
  }
}


import { Component } from '@angular/core';
import { Router, RouterModule } from '@angular/router';
import { InputTextModule } from 'primeng/inputtext';
import { ButtonModule } from 'primeng/button';
import { FormsModule } from '@angular/forms';
import { Uniloader } from '@/elements/cloader/uniloader/uniloader';
import { AuthService } from './AuthGurd/auth.service';
import { ToastModule } from 'primeng/toast';
import { MessageService } from 'primeng/api';

@Component({
  selector: 'app-resetpassword',
  standalone: true,
  imports: [RouterModule, InputTextModule, FormsModule, ButtonModule, Uniloader, ToastModule],
  providers: [MessageService],
  template: `
  <p-toast></p-toast>
  <div class="flex min-h-screen flex-col justify-center px-6 py-12 lg:px-8 bg-gray-900 text-white">
    <div class="sm:mx-auto sm:w-full sm:max-w-sm text-center">
      <img src="https://tailwindcss.com/plus-assets/img/logos/mark.svg?color=indigo&shade=500"
        alt="Your Company" class="mx-auto h-10 w-auto" />
        <h2 class="mt-10 text-2xl font-bold tracking-tight">Reset your password</h2>
      </div>
  
      <div class="mt-10 sm:mx-auto sm:w-full sm:max-w-sm">
        <!-- Step 1: Enter Email -->
        @if (step === 1) {
          <div>
            <label class="block text-sm font-medium text-gray-100">Email</label>
            <input type="email" [(ngModel)]="email" required
               class="mt-2 block w-full rounded-md bg-white/5 px-3 py-1.5 text-white outline-1 outline-white/10
                      placeholder:text-gray-500 focus:outline-2 focus:outline-indigo-500" />
              <button (click)="sendCode()"
                class="mt-4 w-full rounded-md bg-indigo-500 px-3 py-1.5 hover:bg-indigo-400 transition-colors">
                Send Code
              </button>
            </div>
          }
  
          <!-- Step 2: Enter OTP -->
          @if (step === 2) {
            <div>
              <label class="block text-sm font-medium text-gray-100">Enter OTP</label>
              <input type="text" [(ngModel)]="otp" required
               class="mt-2 block w-full rounded-md bg-white/5 px-3 py-1.5 text-white outline-1 outline-white/10
                      placeholder:text-gray-500 focus:outline-2 focus:outline-indigo-500" />
                <button (click)="validateOtp()"
                  class="mt-4 w-full rounded-md bg-indigo-500 px-3 py-1.5 hover:bg-indigo-400 transition-colors">
                  Validate OTP
                </button>
              </div>
            }
  
            <!-- Step 3: Enter New Password -->
            @if (step === 3) {
              <div>
                <label class="block text-sm font-medium text-gray-100">New Password</label>
                <input type="password" [(ngModel)]="newPassword" required
               class="mt-2 block w-full rounded-md bg-white/5 px-3 py-1.5 text-white outline-1 outline-white/10
                      placeholder:text-gray-500 focus:outline-2 focus:outline-indigo-500" />
                  <button (click)="resetPassword()"
                    class="mt-4 w-full rounded-md bg-indigo-500 px-3 py-1.5 hover:bg-indigo-400 transition-colors">
                    Update Password
                  </button>
                </div>
              }
            </div>
  
            @if (showloader) {
              <app-uniloader></app-uniloader>
            }
          </div>
  `
})
export class ResetPassword {
  showloader = false;
  step = 1;
  email = '';
  otp = '';
  newPassword = '';

  constructor(private auth: AuthService, private router: Router, private messageService: MessageService) {}

  showToast(severity: 'success' | 'error' | 'info', summary: string, detail: string) {
    this.messageService.add({ severity, summary, detail, life: 4000 });
  }

  sendCode() {
    if (!this.email) return this.showToast('error', 'Validation', 'Enter your email!');
    this.showloader = true;
    this.auth.sendResetCode(this.email).subscribe({
      next: (res) => {
        this.showloader = false;
        if (res.success) {
          this.step = 2;
          this.showToast('success', 'OTP Sent', 'Check your email for the OTP.');
        } else {
          this.showToast('error', 'Error', res.message || 'Failed to send code.');
        }
      },
      error: (err) => {
        this.showloader = false;
        console.error(err);
        this.showToast('error', 'Error', 'Error sending code.');
      }
    });
  }

  validateOtp() {
    if (!this.otp) return this.showToast('error', 'Validation', 'Enter OTP!');
    this.showloader = true;
    this.auth.validateOtp(this.email, this.otp).subscribe({
      next: (res) => {
        this.showloader = false;
        if (res.success) {
          this.step = 3;
          this.showToast('success', 'OTP Valid', 'OTP validated successfully.');
        } else {
          this.showToast('error', 'Error', res.message || 'Invalid OTP.');
        }
      },
      error: (err) => {
        this.showloader = false;
        console.error(err);
        this.showToast('error', 'Error', 'Error validating OTP.');
      }
    });
  }

  resetPassword() {
    if (!this.newPassword) return this.showToast('error', 'Validation', 'Enter new password!');
    this.showloader = true;
    this.auth.updatePassword(this.email, this.newPassword).subscribe({
      next: (res) => {
        this.showloader = false;
        if (res.success) {
          this.showToast('success', 'Success', 'Password updated successfully!');
          this.router.navigate(['/auth/login']);
        } else {
          this.showToast('error', 'Error', res.message || 'Failed to reset password.');
        }
      },
      error: (err) => {
        this.showloader = false;
        console.error(err);
        this.showToast('error', 'Error', 'Error resetting password.');
      }
    });
  }
}

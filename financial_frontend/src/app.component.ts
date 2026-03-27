import { Component, inject, OnInit } from '@angular/core';
import { NavigationEnd, Router, RouterModule } from '@angular/router';
import { MessageService } from 'primeng/api';
import { Toast } from "primeng/toast";
import { provideRouter, withHashLocation } from '@angular/router';
import { GlobalUserInfo, UserStore } from '@/pages/auth/AuthGurd/userinfo/user.service';
import { AuthService } from '@/pages/auth/AuthGurd/auth.service';
import { FontAwesomeModule } from '@fortawesome/angular-fontawesome';
@Component({
    selector: 'app-root',
    standalone: true,
    imports: [RouterModule, Toast ,FontAwesomeModule],
    template: `
      <p-toast></p-toast>
    <router-outlet></router-outlet>`,
    providers: [
    MessageService   
   ],
})
export class AppComponent implements OnInit {
    private auth = inject(AuthService);

  ngOnInit() {
    if (!this.auth.isLoggedIn()) {
      return;
    }

    const stored = localStorage.getItem('auth_token');
    if (!stored) return;

    const userData: GlobalUserInfo = JSON.parse(stored);
    console.log("userData for refreash",userData)
    const usercode = userData.user.userCode;
    const password  = userData.user.passwordHash;
 
    if (!password) return;

    this.auth.refreshUserContext(usercode, password).subscribe({
      next: res => {
        if (res && res.success) {
          console.log('Refresh login success', res);
        } else {
          console.warn('Refresh login failed', res);
        }
      },
      error: err => {
        console.error('Error during refresh login', err);
      }
    });

  }
}





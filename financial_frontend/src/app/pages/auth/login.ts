
import {Component, inject, OnChanges, OnInit, SimpleChanges} from '@angular/core';
import {AuthLogoWidget} from '@/pages/auth/components/authlogowidget';
import {GoogleWidget} from '@/pages/auth/components/googlewidget';
import {AppleWidget} from '@/pages/auth/components/applewidget';
import {Router, RouterModule} from '@angular/router';
import {InputTextModule} from 'primeng/inputtext';
import {CheckboxModule} from 'primeng/checkbox';
import {ButtonModule} from 'primeng/button';
import { AuthService } from './AuthGurd/auth.service';
import { FormsModule } from '@angular/forms';
import { Uniloader } from "@/elements/cloader/uniloader/uniloader";
import {  UserStore } from './AuthGurd/userinfo/user.service';
import { MessageService } from 'primeng/api';
import { ToastModule } from 'primeng/toast';
import { sound } from '@pixi/sound';

import { Injectable } from '@angular/core';
import { BehaviorSubject } from 'rxjs';
import { AppStateService } from './app-state.service';

@Component({
    selector: 'app-login',
    standalone: true,
    imports: [RouterModule, InputTextModule, FormsModule, CheckboxModule, ButtonModule, Uniloader, ToastModule],
    providers: [MessageService],
   
   
   
//    template: `
 

// <div class="financialbit-wrapper" [class.slide-up]="loginSuccess">

//     <!-- TOP IMAGE SECTION -->
//     <div class="top-illustration">
//         <img src="assets/images/futureforecast.png" alt="Financialbit Illustration" />
//         <h1 class="brand-title">Financialbit</h1>
//     </div>

//     <!-- LOWER LOGIN PANEL -->
//     <div class="bottom-login-panel">

//         <form (ngSubmit)="onLogin()" class="login-form">

//             <div class="field-row">
//                 <div class="field-col">
//                     <label>User id</label>
//                     <input
//                         pInputText
//                         [(ngModel)]="username"
//                         name="username"
//                         required
//                         placeholder="Enter the user id"
//                     />
//                 </div>

//                 <div class="flex flex-col items-end gap-2">
//                   <div class="field-col">
//                       <label>Password</label>
//                       <input
//                           pInputText
//                           type="password"
//                           [(ngModel)]="password"
//                           name="password"
//                           required
//                           placeholder="Enter the password ******"
//                       />
//                   </div>

//                   <div class="forgot-row">
//                       <a [routerLink]="['/auth/reset-password']">Forget password</a>
//                   </div>
//                 </div>

//                 <div class="button-col">
//                     <button
//                         pButton
//                         type="submit"
//                         label="Go to Financialbit"
//                         [loading]="showloader">
//                     </button>
//                 </div>
//             </div>
//             @if (networkError) {
//                 <div class="error-box">
//                     {{ networkError }}
//                 </div>
//             }

//         </form>

//     </div>

// </div>

// <app-uniloader *ngIf="showloader"></app-uniloader>

//     `,
//     styles: [`

// .financialbit-wrapper {
//     width: 100vw;
//     height: 100vh;
//     display: flex;
//     flex-direction: column;
//     background-color: #FFFFFF;
//     align-items: center;
//     justify-content: center;
//     overflow: hidden;
//     transition: transform 0.8s cubic-bezier(.86,0,.07,1), opacity 0.5s;
// }

// .financialbit-wrapper.slide-up {
//     transform: translateY(-100%);
//     opacity: 0;
// }
// .top-illustration {
//     width: 65vw;
//     height: 70vh;
//     border-radius: 8px 8px 0 0;
//     display: flex;
//     align-items: center;
//     justify-content: center;
//     position: relative;
// }

// .top-illustration img {
//     width: 100%;
//     height: 100%;
// }

// .brand-title {
//     position: absolute;
//     right: 7%;
//     top: 10vh;
//     font-size:2rem !important; 
//     font-weight: 800;
//     color: #222;
// }

// .bottom-login-panel {
//     width: 65vw;
//     border-radius: 0 0 8px 8px;
// }

// .login-form {
//     width: 100%;
// }

// .field-row {
//     display: flex;
//     align-items: flex-start;
//     justify-content: flex-end;
//     gap: 20px;
// }

// .field-col {
//     display: flex;
//     flex-direction: column;
//     // flex: 1;
// }

// .field-col label {
//     font-size: 8px;
//     margin-bottom: 4px;
//     font-weight: 600;
// }

// .field-col input {
//     height: 2rem;
//     width:14rem; 
// }

// .button-col {
//     display: flex;
//     align-items: flex-end;
// }

// .button-col button {
//     height: 36px;
//     padding: 0 20px;
//     border-radius: 4px;
//     margin-top: 1rem;
// }

// .forgot-row {
//     text-align: center;
//     margin-top: 8px;
// }

// .forgot-row a {
//     font-size: 12px;
//     text-decoration: underline;
//     cursor: pointer;
//     color: #000;
//     font-weight: 700;
// }

// .error-box {
//     margin-top: 10px;
//     padding: 8px;
//     text-align: center;
//     font-size: 13px;
//     color: #d32f2f;
// }


//     `]


template: `

<div class="financialbit-wrapper" [class.slide-up]="loginSuccess">

    <!-- TOP IMAGE SECTION -->
    <div class="top-illustration">
        <img 
            src="assets/images/futureforecast2.png"
            alt="Financialbit Illustration"
            loading="eager"
            decoding="async"
            fetchpriority="high"
        />
        <h1 class="brand-title">Financialbit</h1>
    </div>

    <!-- LOWER LOGIN PANEL -->
    <div class="bottom-login-panel">

        <form (ngSubmit)="onLogin()" class="login-form">

            <div class="field-row">
                <div class="field-col">
                    <label>User id</label>
                    <input
                        pInputText
                        [(ngModel)]="username"
                        name="username"
                        required
                        placeholder="Enter the user id"
                    />
                </div>

                <div class="flex flex-col items-end gap-2">
                  <div class="field-col">
                      <label>Password</label>
                      <input
                          pInputText
                          type="password"
                          [(ngModel)]="password"
                          name="password"
                          required
                          placeholder="Enter the password ******"
                      />
                  </div>

                  <div class="forgot-row">
                      <a [routerLink]="['/auth/reset-password']">Forget password</a>
                  </div>
                </div>

                <div class="button-col">
                    <button
                        pButton
                        type="submit"
                        label="Go to Financialbit"
                        [loading]="showloader">
                    </button>
                </div>
            </div>

            @if (networkError) {
                <div class="error-box">
                    {{ networkError }}
                </div>
            }

        </form>

    </div>

</div>


<app-uniloader *ngIf="showloader"></app-uniloader>
`


,
styles: [`

.financialbit-wrapper {
    width: 100vw;
    height: 100vh;
    display: flex;
    flex-direction: column;
    background-color: #FFFFFF;
    align-items: center;
    justify-content: center;
    overflow: hidden;

    /* smoother & more premium motion */
    transition: transform 1.1s cubic-bezier(0.22, 1, 0.36, 1),
                opacity 0.6s ease;
    will-change: transform, opacity;
}

.financialbit-wrapper.slide-up {
    transform: translateY(-110%);
    opacity: 0;
}

/* ---------- TOP IMAGE ---------- */

.top-illustration {
    width: min(75vw, 1100px);
    height: 70vh;
    max-height: 650px;
    border-radius: 8px 8px 0 0;
    display: flex;
    align-items: center;
    justify-content: center;
    position: relative;
}

.top-illustration img {
    width: 100%;
    height: 100%;
    object-fit: contain;

    /* image clarity enhancement */
    image-rendering: -webkit-optimize-contrast;
    image-rendering: crisp-edges;
    backface-visibility: hidden;
}

.brand-title {
    position: absolute;
    right: 7%;
    top: 10vh;
    font-size: clamp(1.5rem, 2vw, 2.3rem);
    font-weight: 800;
    color: #222;
}

/* ---------- BOTTOM PANEL ---------- */

.bottom-login-panel {
    width: min(65vw, 1100px);
    border-radius: 0 0 8px 8px;
}

.login-form {
    width: 100%;
}

/* ---------- FIELD ROW ---------- */

.field-row {
    display: flex;
    align-items: flex-start;
    justify-content: flex-end;
    gap: 20px;
    flex-wrap: wrap; /* enables mobile stacking */
}

.field-col {
    display: flex;
    flex-direction: column;
}

.field-col label {
    font-size: 0.7rem;
    margin-bottom: 4px;
    font-weight: 700;
}

.field-col input {
    height: 2.2rem;
    width: clamp(12rem, 18vw, 16rem);
}

.button-col {
    display: flex;
    align-items: flex-end;
}

.button-col button {
    height: 2.2rem;
    padding: 0 20px;
    border-radius: 4px;
    margin-top: 1.3rem;
    background-color: #504F50;
}

/* ---------- FORGOT ---------- */

.forgot-row {
    text-align: center;
    margin-top: 8px;
}

.forgot-row a {
    font-size: 12px;
    text-decoration: underline;
    cursor: pointer;
    color: #000;
    font-weight: 700;
}

/* ---------- ERROR ---------- */

.error-box {
    margin-top: 10px;
    padding: 8px;
    text-align: center;
    font-size: 13px;
    color: #d32f2f;
}

/* ---------- MOBILE OPTIMIZATION ---------- */

@media (max-width: 1024px) {
    .top-illustration {
        width: 90vw;
        height: 55vh;
    }

    .bottom-login-panel {
        width: 90vw;
    }

    .field-row {
        justify-content: center;
    }
}

@media (max-width: 600px) {

    .financialbit-wrapper {
        justify-content: flex-start;
        padding-top: 20px;
    }

    .top-illustration {
        width: 95vw;
        height: 40vh;
    }

    .bottom-login-panel {
        width: 95vw;
    }

    .field-row {
        flex-direction: column;
        align-items: center;
        gap: 15px;
    }

    .field-col input {
        width: 80vw;
    }

    .button-col {
        width: 100%;
        justify-content: center;
    }

    .button-col button {
        width: 80vw;
    }
}


`]
})








export class Login implements OnInit {
  showloader=false
  username = '';
  password = '';
  networkError: string = '';
  loginSuccess = false;



  userStore = inject(UserStore);
  
  constructor(
    private auth: AuthService,
    private router: Router,
    private messageService: MessageService,
    private appState: AppStateService
    // private userService: UserService
  ) {
    
  }


ngOnInit() {


  sound.add('loginSuccess', {
    url: 'assets/sounds/loginsound2.mp3',
    sprites: {
      short: {
        start: 0,   // start at 0.5 seconds
        end: 1.2      // end at 1.2 seconds
      }
    }
  });
  // If page loads and already offline
  if (!navigator.onLine) {
    this.networkError = 'Connection to the internet is lost.';
  }

  // When internet goes OFF
  window.addEventListener('offline', () => {
    this.networkError = 'Connection to the internet is lost.';
  });

  // When internet comes BACK
  window.addEventListener('online', () => {
    this.networkError = '';
  });
}




  ngOnChanges(changes: SimpleChanges): void {
     this.userStore.setDashboardState(true);
    }


onLogin() {
    this.showloader=true
    console.log("Attempting login for:", this.username);
    this.auth.login(this.username, this.password).subscribe({
      next: (res) => {
        console.log("API Response from login page:", res);
        
      
        if (res && res.success) {
          console.log("Login successful, redirecting...");
            this.messageService.add({ severity: 'success', summary: 'Error', detail: res.message });
            
          //  this.userService.setUser(res.result);
           this.userStore.setUser(res.result);
                    this.loginSuccess = true;
                    sound.play('loginSuccess', { sprite: 'short' });

       
          // this.router.navigate(['/']);
          setTimeout(() => {
            
            this.router.navigate(['/']);
            this.showloader=false
          }, 500);
        } else {
              this.showloader=false
          // console.error("Login failed:", res?.message || "Invalid credentials.");
            this.messageService.add({ severity: 'error', summary: 'Error', detail: "failed to login.Please refresh and try again or call it support" });

        }
      },
      error: (err) => {
        // console.error("Login API Error in component:", err);
            this.messageService.add({ severity: 'error', summary: 'Error', detail: err , life: 5000 });
            this.showloader=false
        alert("An error occurred during login. Please try again.");
      }
    });
  }

    
}

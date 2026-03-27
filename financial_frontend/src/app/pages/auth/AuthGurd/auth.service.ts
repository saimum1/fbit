import { Component, Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { catchError, Observable, of, tap, throwError } from 'rxjs';
import { environment } from 'src/environments/environment';


@Injectable({ providedIn: 'root' })
export class AuthService {


    private apiUrl = environment.productionApiUrl;
    private url = `${this.apiUrl}/api/v1/auth/login`;
    private proejctid= 6
  constructor(private http: HttpClient) { }

   

    login(userCode: string, password: string): Observable<any> {
       console.log('logging in...',this.url);
    const body = {
      usercode: userCode,
      password: password,
      projectId: this.proejctid.toString()  
    };

    return this.http.post<any>(this.url, body).pipe(
      tap(res => {
        if (res && res.success) {
          localStorage.setItem('auth_token', JSON.stringify(res.result));
          console.log("Login successful, token set.",res.result);
        }
      }),
      catchError(err => {
        // console.error("Login API Error:", err);
        return of(false);
      })
      
    );
  }



//   refreshUserContext(): Observable<any> {
//   return this.http.get<any>(`${this.apiUrl}/api/v1/auth/me`).pipe(
//     tap(res => {
//       if (res?.success) {
//         localStorage.setItem('auth_token', JSON.stringify(res.result));
//       }
//     }),
//     catchError(() => of(null))
//   );
// }


  //   refreshUserContext(userCode: string, password: string): Observable<any> {
  //     var refreshUrl = `${this.apiUrl}/api/v1/auth/refresh-login`;
  //      console.log('refresshing ',refreshUrl);
  //       const body = {
  //         usercode: userCode,
  //         password: password,
  //         projectId: this.proejctid.toString()  
  //       };

  //   return this.http.post<any>(refreshUrl, body).pipe(
  //     tap(res => {
  //       if (res && res.success) {
  //         // localStorage.setItem('refresh user data', JSON.stringify(res.result));
  //         console.log("Login successful, token set.",res.result);
  //       }
  //     }),
  //     catchError(err => {
  //       // console.error("Login API Error:", err);
  //       return of(false);
  //     })
      
  //   );
  // }


refreshUserContext(userCode: string, password: string): Observable<any> {
  const refreshUrl = `${this.apiUrl}/api/v1/auth/refresh-login`;

  const body = {
    usercode: userCode,
    password,
    projectId: this.proejctid.toString()
  };

  return this.http.post<any>(refreshUrl, body).pipe(
    tap(res => {
      if (res?.success) {

        // 1️⃣ Read old stored data
        const stored = localStorage.getItem('auth_token');
        if (!stored) return;

        const oldData = JSON.parse(stored);
        console.log("new data",res.result)
        console.log("old data",oldData?.token)
        var data= { 
          ...res.result,
          token: oldData?.token
        };

    
        localStorage.setItem('auth_token', JSON.stringify(data));

        console.log('User refreshed',data);
      }
    }),
    catchError(() => of(false))
  );
}



  isLoggedIn(): boolean {
    return !!localStorage.getItem('auth_token');
  }

  logout() {
    localStorage.removeItem('auth_token');
  }

  checkToken() {
      const token = localStorage.getItem('auth_token');
      return token?true:false;
    }






    sendResetCode(email: string): Observable<any> {
    const url = `${this.apiUrl}/api/v1/auth/send-otp`;
    return this.http.post<any>(url, { email }).pipe(
      catchError(err => throwError(() => err))
    );
  }

  // ------------------ Validate OTP ------------------
  validateOtp(email: string, otp: string): Observable<any> {
    const url = `${this.apiUrl}/api/v1/auth/validate-otp`;
    return this.http.post<any>(url, { email, otp }).pipe(
      catchError(err => throwError(() => err))
    );
  }

  // ------------------ Reset Password ------------------
  updatePassword(email: string, newPassword: string): Observable<any> {
    const url = `${this.apiUrl}/api/v1/auth/reset-password`;
    return this.http.post<any>(url, { email, newPassword }).pipe(
      catchError(err => throwError(() => err))
    );
  }


}


  
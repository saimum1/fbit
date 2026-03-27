
import { inject } from '@angular/core';
import { CanActivateFn, Router, ActivatedRouteSnapshot } from '@angular/router';
import { AuthService } from './auth.service';
import { UserStore } from './userinfo/user.service';

export const AuthGuard: CanActivateFn = (route: ActivatedRouteSnapshot) => {
    console.log("authguard checking---");

    const auth = inject(AuthService);
    const router = inject(Router);
    const userStore = inject(UserStore); 

    if (!auth.isLoggedIn()) {
        return router.parseUrl('/auth/login');
    }

    // Get route's required permission key
    const routePermissionKey = route.data['permissionKey'] as string | undefined;

    if (!routePermissionKey) {
        // No permission key on route, allow access
        return true;
    }

    // Get user's allowed menu keys from the injected instance
    const allowedKeys = userStore.allowedMenuKeys(); // ✅ instance method

    if (allowedKeys.includes(routePermissionKey)) {
        return true; // user has access
    } else {
        return router.parseUrl('/notfound');
    }

    
};
 
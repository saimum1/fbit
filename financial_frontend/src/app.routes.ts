import { Routes } from '@angular/router';
import { AppLayout } from '@/layout/components/app.layout';
import { LandingLayout } from '@/layout/components/app.landinglayout';
import { AuthLayout } from '@/layout/components/app.authlayout';
import { Notfound } from '@/pages/notfound/notfound';
import { AuthGuard } from '@/pages/auth/AuthGurd/auth.guard';
import { NoAuthGuard } from '@/pages/auth/AuthGurd/no-auth.guard';
import { dashboardlayout } from '@/layout/components/app.dashboardlayout';

export const appRoutes: Routes = [
    {
        path: '',
        component: dashboardlayout,
        children: [
            {
                path: '',

                loadComponent: () => import('@/module/landingdashboard/landingdashboard').then((c) => c.Landingdashboard),
                data: { breadcrumb: 'Module' }
            }
        ]
    },

    // =============================
    // 🔐 MAIN APP (Protected)
    // =============================

    {
        path: 'bomcheck',
        component: AppLayout,
        canActivate: [AuthGuard],
        canActivateChild: [AuthGuard],
        children: [
            {
                path: 'samplecheck',
                loadComponent: () => import('@/module/samplecheck/sample-home/sample-home').then((c) => c.SampleHome),
                data: { breadcrumb: 'Sample Check' }
            }
        ]
    },

    {
        path: 'user',
        component: AppLayout,
        canActivate: [AuthGuard],
        canActivateChild: [AuthGuard],
        children: [
            {
                path: 'profile',
                loadComponent: () => import('@/module/usermanagement/profile/profile').then((c) => c.ProfileComponent),
                data: { breadcrumb: 'Profile' }
            },

            {
                path: 'user/register',
                loadComponent: () => import('@/module/usermanagement/userlist/userlist').then((c) => c.Userlist),
                data: { breadcrumb: `User list`, permissionkey: 'as12' }
            },
            {
                path: 'user/userrole',
                loadComponent: () => import('@/module/usermanagement/userrolelist/userrolelist').then((c) => c.Userrolelist),
                data: { breadcrumb: `User role`, permissionkey: 'a1s12' }
            },
            {
                path: 'user/menu',
                loadComponent: () => import('@/module/usermanagement/menulist/menulist').then((c) => c.Menulist),
                data: { breadcrumb: `Menu`, permissionkey: 'a1s12' }
            },
            {
                path: 'user/groupmenu',
                loadComponent: () => import('@/module/usermanagement/createpermission/createpermission').then((c) => c.CreatePermissionComponent),
                data: { breadcrumb: `Group Menu Permission`, permissionkey: 'a1s12' }
            }
        ]
    },

    {
        path: 'machine',
        component: AppLayout,
        canActivate: [AuthGuard],
        canActivateChild: [AuthGuard],
        children: [
            {
                path: 'machinedashboard',
                loadComponent: () => import('@/module/MachineMaintenance/Settings/dashboard/dashboard').then((c) => c.Dashboard),
                data: { breadcrumb: 'Dashboard' }
            },
            {
                path: 'app-machine-complain',
                loadComponent: () => import('@/module/MachineMaintenance/machine-complain/machine-complain').then((c) => c.MachineComplain),
                data: { breadcrumb: `Machine Complain` }
            },
            {
                path: 'techinchargeapproval',
                loadComponent: () => import('@/module/MachineMaintenance/techinchargeapp/techinchargeapp').then((c) => c.Techinchargeapp),
                data: { breadcrumb: `Tech In Charge Approval` }
            },

            {
                path: 'techincalmanagerapproval',
                loadComponent: () => import('@/module/MachineMaintenance/technicalmanager/technicalmanager').then((c) => c.Technicalmanager),
                data: { breadcrumb: `Technical Manager Approval` }
            },

            {
                path: 'spreceivingstatus',
                loadComponent: () => import('@/module/MachineMaintenance/sp-receiving-status/sp-receiving-status').then((c) => c.SpReceivingStatus),
                data: { breadcrumb: `SP Receiving status` }
            },

            {
                path: 'productionmanagerapproval',
                loadComponent: () => import('@/module/MachineMaintenance/productionmanager/productionmanager').then((c) => c.Productionmanager),
                data: { breadcrumb: `Production Manager Approval` }
            },

            {
                path: 'techofficersprequeststatus',
                loadComponent: () => import('@/module/MachineMaintenance/techofficer/techofficer').then((c) => c.Techofficer),
                data: { breadcrumb: `Tech Officer Approval` }
            },

            {
                path: 'techdgmapproval',
                loadComponent: () => import('@/module/MachineMaintenance/techdgm/techdgm').then((c) => c.Techdgm),
                data: { breadcrumb: `Tech DGM Approval` }
            },

            {
                path: 'storeofficer',
                loadComponent: () => import('@/module/MachineMaintenance/storeofficer/storeofficer').then((c) => c.Storeofficer),
                data: { breadcrumb: `Store Officer` }
            },

            {
                path: 'fixedmachine',
                loadComponent: () => import('@/module/MachineMaintenance/fixed-machine/fixed-machine').then((c) => c.FixedMachine),
                data: { breadcrumb: `Fixed Machine` }
            },
            {
                path: 'sprequeststatus',
                loadComponent: () => import('@/module/MachineMaintenance/sp-request-status/sp-request-status').then((c) => c.SpRequestStatusComponent),
                data: { breadcrumb: `SP Request Status` }
            },
            {
                path: 'waitingmachine',
                loadComponent: () => import('@/module/MachineMaintenance/waiting-machine/waiting-machine').then((c) => c.WaitingMachine),
                data: { breadcrumb: `Waiting Machine` }
            },
            {
                path: 'inprogressmachine',
                loadComponent: () => import('@/module/MachineMaintenance/inprogress-machine/inprogress-machine').then((c) => c.InProgressMachine),
                data: { breadcrumb: `In-progress Machine` }
            },

            {
                path: 'unitlist',
                loadComponent: () => import('@/module/MachineMaintenance/Settings/unit-register/unit-register').then((c) => c.UnitRegister),
                data: { breadcrumb: `Unit list` }
            },

            {
                path: 'zonelist',
                loadComponent: () => import('@/module/MachineMaintenance/Settings/zone-register/zone-register').then((c) => c.ZoneRegister),
                data: { breadcrumb: `Zone list` }
            },

            {
                path: 'machinelist',
                loadComponent: () => import('@/module/MachineMaintenance/Settings/machine-register/machine-register').then((c) => c.MachineRegister),
                data: { breadcrumb: `Machine list` }
            },
            {
                path: 'nocform',
                loadComponent: () => import('@/module/YarnRequisition/nocform/nocform').then((c) => c.Nocform),
                data: { breadcrumb: 'Style Wise Yarn & (RM) NOC' }
            }
        ]
    },

    {
        path: 'yarn',
        component: AppLayout,
        canActivate: [AuthGuard],
        canActivateChild: [AuthGuard],
        children: [
            {
                path: 'nocform',
                loadComponent: () => import('@/module/YarnRequisition/nocform/nocform').then((c) => c.Nocform),
                data: { breadcrumb: 'Style Wise Yarn & (RM) NOC' }
            },
            {
                path: 'nocpendinglist',
                loadComponent: () => import('@/module/YarnRequisition/nocpendinglist/nocpendinglist').then((c) => c.Nocpendinglist),
                data: { breadcrumb: 'NOC Pending List' }
            },
            {
                path: 'approvalsettings',
                loadComponent: () => import('@/module/YarnRequisition/approvalsettings/approvalsettings').then((c) => c.Approvalsettings),
                data: { breadcrumb: 'Approval Settings' }
            }
        ]
    },

    {
        path: 'finbit',
        component: AppLayout,
        canActivate: [AuthGuard],
        canActivateChild: [AuthGuard],
        children: [
            {
                path: 'nocform',
                loadComponent: () => import('@/module/YarnRequisition/nocform/nocform').then((c) => c.Nocform),
                data: { breadcrumb: 'Style Wise Yarn & (RM) NOC' }
            },
            {
                path: 'nocpendinglist',
                loadComponent: () => import('@/module/YarnRequisition/nocpendinglist/nocpendinglist').then((c) => c.Nocpendinglist),
                data: { breadcrumb: 'NOC Pending List' }
            },
            {
                path: 'calender',
                loadComponent: () => import('@/module/Finbit/calendar/calendar').then((c) => c.Calendar),
                data: { breadcrumb: 'Calender' }
            }
        ]
    },

    {
        path: 'gpq',
        component: AppLayout,
        canActivate: [AuthGuard],
        canActivateChild: [AuthGuard],
        children: [
            {
                path: 'gpq-list',
                loadComponent: () => import('@/module/GPQ/gpqlist/gpqlist').then((c) => c.Gpqlist),
                data: { breadcrumb: 'GPQ List' }
            }
        ]
    },
    // =============================
    // 🔑 AUTHENTICATION AREA
    // =============================
    {
        path: 'auth',
        component: AuthLayout,
        canActivate: [NoAuthGuard],
        children: [
            { path: 'login', loadComponent: () => import('@/pages/auth/login').then((c) => c.Login) },
            { path: 'verification', loadComponent: () => import('@/pages/auth/verification').then((c) => c.Verification) },
            { path: 'forgot-password', loadComponent: () => import('@/pages/auth/forgotpassword').then((c) => c.ForgotPassword) },
            { path: 'new-password', loadComponent: () => import('@/pages/auth/newpassword').then((c) => c.NewPassword) },
            { path: 'lock-screen', loadComponent: () => import('@/pages/auth/lockscreen').then((c) => c.LockScreen) },
            { path: 'reset-password', loadComponent: () => import('@/pages/auth/resetpassword').then((c) => c.ResetPassword) }
        ]
    },

    // =============================
    // ❌ NOT FOUND
    // =============================
    { path: 'notfound', component: Notfound },

    { path: '**', redirectTo: 'notfound' }
];

import { Component, computed, inject, signal } from '@angular/core';

import { Router, RouterModule } from '@angular/router';
import { AppMenuitem } from './app.menuitem';
import { UserStore } from '@/pages/auth/AuthGurd/userinfo/user.service';

@Component({
    selector: '[app-menu]',
    standalone: true,
    imports: [AppMenuitem, RouterModule],
    template: `
        <ul class="layout-menu">
            @for (item of filteredMenu(); track item; let i = $index) {
                @if (!item.separator) {
                    <li app-menuitem [item]="item" [index]="i" [root]="true"></li>
                }
                @if (item.separator) {
                    <li class="menu-separator"></li>
                }
            }
        </ul>
    `
})
export class AppMenu {
    private userStore = inject(UserStore);
    private autoRouted = false;
    private router = inject(Router);
    // Define the model as a signal to track changes
    model = signal<any[]>([
        {
            items: [
                {
                    label: `Sample Dashboard`,
                    icon: 'pi pi-fw pi-chart-bar',
                    permissionKey: 'sampledashboard', // Add permission key
                    routerLink: ['/bomcheck/samplecheck']
                }
            ]
        },
        {
            label: '',
            icon: 'pi pi-th-large',
            // permissionKey: 'user-settings',
            items: [
                {
                    label: 'User',
                    icon: 'pi pi-fw pi-comment',
                    // permissionKey: 'user-management', // Add permission key
                    items: [
                        {
                            label: 'Create User',
                            icon: 'pi pi-fw pi-user',
                            permissionKey: 'createuser', // Add permission key
                            routerLink: ['/user/user/register'],
                            command: () => {
                                this.userStore.setCurrentMenu('createuser');
                            }
                        },
                        {
                            label: 'Create Role',
                            icon: 'pi pi-fw pi-shield',
                            permissionKey: 'createrole', // Add permission key
                            routerLink: ['/user/user/userrole']
                        },
                        {
                            label: 'Menu',
                            icon: ' pi pi-fw pi-align-justify',
                            permissionKey: 'menu',
                            routerLink: ['/user/user/menu']
                        },
                        {
                            label: 'Group Menu Mapping',
                            permissionKey: 'gmp',
                            icon: 'pi pi-fw pi-users',
                            routerLink: ['/user/user/groupmenu']
                        },
                        {
                            label: 'Profile',
                            permissionKey: 'profile',
                            icon: 'pi pi-fw pi-users',
                            routerLink: ['/user/profile']
                        }
                    ]
                }
            ]
        },

        // machine maintenance menu items

        {
            label: '',
            icon: 'pi pi-cog',
            items: [
                {
                    label: `Machine Maintenance Dashboard`,
                    icon: 'pi pi-fw pi-chart-bar',
                    permissionKey: 'machinedashboard',
                    routerLink: ['/machine/machinedashboard']
                },
                {
                    label: 'Machine Issue',
                    icon: 'pi pi-ticket',
                    items: [
                        {
                            label: 'Machine Complain',
                            icon: 'pi pi-list',
                            permissionKey: 'machcomplistpage',
                            command: () => this.userStore.setCurrentMenu('machcomplistpage'),
                            routerLink: ['/machine/app-machine-complain']
                        },
                        {
                            label: 'Fixed Machine',
                            icon: 'pi pi-check-circle',
                            permissionKey: 'fixedmachinelistpage',
                            command: () => this.userStore.setCurrentMenu('fixedmachinelistpage'),

                            routerLink: ['/machine/fixedmachine']
                        }
                        // {
                        //     label: 'SP Request Status',
                        //     icon: 'pi pi-info-circle',
                        //     permissionKey: 'sprequestlistpage',
                        //     command: () => this.userStore.setCurrentMenu('sprequestlistpage'),

                        //     routerLink: ['/techofficersprequeststatus']
                        // }
                    ]
                },
                {
                    label: 'Technician',
                    icon: 'pi pi-users',
                    items: [
                        {
                            label: 'Waiting Machine',
                            icon: 'pi pi-clock',

                            permissionKey: 'waitingmachinelistpage',
                            command: () => this.userStore.setCurrentMenu('waitingmachinelistpage'),

                            routerLink: ['/machine/waitingmachine']
                        },
                        {
                            label: 'In-Progress Machine',
                            icon: 'pi pi-spinner pi-spin',
                            permissionKey: 'inprogressmachinelistpage',
                            command: () => this.userStore.setCurrentMenu('inprogressmachinelistpage'),

                            routerLink: ['/machine/inprogressmachine']
                        },
                        {
                            label: 'SP Request Status',
                            icon: 'pi pi-ticket',
                            permissionKey: 'techniciansprequestpage',
                            command: () => this.userStore.setCurrentMenu('techniciansprequestpage'),
                            routerLink: ['/machine/sprequeststatus']
                        },
                        {
                            label: 'SP Receiving Status',
                            icon: 'pi pi-download',
                            permissionKey: 'sprecievepage',
                            command: () => this.userStore.setCurrentMenu('sprecievepage'),
                            routerLink: ['/machine/spreceivingstatus']
                        }
                    ]
                },

                {
                    label: 'Approval',
                    icon: 'pi pi-users',
                    items: [
                        {
                            label: 'Tech In Charge',
                            icon: 'pi pi-briefcase',
                            permissionKey: 'techinchargepage',
                            command: () => this.userStore.setCurrentMenu('techinchargepage'),
                            routerLink: ['/machine/techinchargeapproval']
                        },
                        {
                            label: 'Tech Officer',
                            icon: 'pi pi-briefcase',
                            permissionKey: 'sprequestlistpage',
                            command: () => this.userStore.setCurrentMenu('sprequestlistpage'),
                            routerLink: ['/machine/techofficersprequeststatus']
                        },
                        {
                            label: 'Production Manager',
                            icon: 'pi pi-briefcase',
                            permissionKey: 'productionmanagerpage',
                            command: () => this.userStore.setCurrentMenu('productionmanagerpage'),
                            routerLink: ['/machine/productionmanagerapproval']
                        },
                        {
                            label: 'Technical Manager',
                            icon: 'pi pi-briefcase',
                            permissionKey: 'technicalmanagerpage',
                            command: () => this.userStore.setCurrentMenu('technicalmanagerpage'),
                            routerLink: ['/machine/techincalmanagerapproval']
                        },

                        {
                            label: 'Tech DGM',
                            icon: 'pi pi-briefcase',
                            permissionKey: 'techdgmpage',
                            command: () => this.userStore.setCurrentMenu('techdgmpage'),
                            routerLink: ['/machine/techdgmapproval']
                        }
                    ]
                },

                {
                    label: 'Store Officer',
                    icon: 'pi pi-box',
                    permissionKey: 'storeofficerpage',
                    command: () => this.userStore.setCurrentMenu('storeofficerpage'),
                    routerLink: ['/machine/storeofficer']
                },
                {
                    label: 'Settings',
                    icon: 'pi pi-cog',
                    items: [
                        {
                            label: 'Unit',
                            icon: 'pi pi-clock',

                            permissionKey: 'unitlistpage',
                            command: () => this.userStore.setCurrentMenu('unitlistpage'),

                            routerLink: ['/machine/unitlist']
                        },
                        {
                            label: 'Zone',
                            icon: 'pi pi-spinner pi-spin',
                            permissionKey: 'zonelistpage',
                            command: () => this.userStore.setCurrentMenu('zonelistpage'),

                            routerLink: ['/machine/zonelist']
                        },
                        {
                            label: 'Machine',
                            icon: 'pi pi-ticket',
                            permissionKey: 'machinelistpage',
                            command: () => this.userStore.setCurrentMenu('machinelistpage'),
                            routerLink: ['/machine/machinelist']
                        }
                    ]
                }
            ]
        },

        // yarn requisition menu items

        {
            label: '',
            icon: 'pi pi-th-large',
            items: [
                {
                    label: 'Yarn Requisition',
                    icon: 'pi pi-fw pi-comment',
                    // permissionKey: 'user-management', // Add permission key
                    items: [
                        {
                            label: 'Style Wise NOC',
                            icon: 'pi pi-fw pi-pen-to-square',
                            permissionKey: 'nocform', // Add permission key
                            routerLink: ['/yarn/nocform'],
                            command: () => {
                                this.userStore.setCurrentMenu('nocform');
                            }
                        },
                        {
                            label: 'NOC Pending List',
                            icon: 'pi pi-fw pi-clock',
                            permissionKey: 'nocform', // Add permission key
                            routerLink: ['/yarn/nocpendinglist'],
                            command: () => {
                                this.userStore.setCurrentMenu('nocform');
                            }
                        },
                        {
                            label: 'Approval Settings',
                            icon: 'pi pi-fw pi-clock',
                            permissionKey: 'nocform', // Add permission key
                            routerLink: ['/yarn/approvalsettings'],
                            command: () => {
                                this.userStore.setCurrentMenu('nocform');
                            }
                        }
                    ]
                }
            ]
        },

        // Finbit menu items

        {
            label: '',
            icon: 'pi pi-th-large',
            items: [
                {
                    label: 'FintBit',
                    icon: 'pi pi-fw pi-money-bill',
                    // permissionKey: 'user-management', // Add permission key
                    items: [
                        {
                            label: 'Style Wise NOC',
                            icon: 'pi pi-fw pi-pen-to-square',
                            permissionKey: 'calender', // Add permission key
                            routerLink: ['/finbit/nocform'],
                            command: () => {
                                this.userStore.setCurrentMenu('calender');
                            }
                        },
                        {
                            label: 'Calender',
                            icon: 'pi pi-fw pi-calendar',
                            permissionKey: 'calender', // Add permission key
                            routerLink: ['/finbit/calender'],
                            command: () => {
                                this.userStore.setCurrentMenu('calender');
                            }
                        }
                    ]
                }
            ]
        },

        //  GPQ

        {
            label: '',
            icon: 'pi pi-th-large',
            items: [
                {
                    label: 'GPQ',
                    icon: 'pi pi-fw pi-comment',
                    // permissionKey: 'user-management', // Add permission key
                    items: [
                        {
                            label: 'GPQ List',
                            icon: 'pi pi-fw pi-pen-to-square',
                            permissionKey: 'gpqlist', // Add permission key
                            routerLink: ['/gpq/gpq-list'],
                            command: () => {
                                this.userStore.setCurrentMenu('gpqlist');
                            }
                        }
                    ]
                }
            ]
        }
    ]);

    filteredMenu = computed(() => {
        const ctx = this.userStore.user()?.userContext;

        if (!ctx) return [];
        const projectId = this.userStore.getCurrentProjectId();
        if (!ctx || !projectId) return [];

        // Find only the selected project
        const project = ctx.Projects.find((p) => p.Id === projectId);
        if (!project) return [];

        // const allowedKeys = new Set(ctx.Projects.flatMap((p) => p.Menus.map((m) => m.MenuPermissionKey)));
        const allowedKeys = new Set(project.Menus.map((m) => m.MenuPermissionKey));

        console.log('sow keys', allowedKeys);
        const filterItems = (items: any[]): any[] => {
            return items
                .map((item) => {
                    if (item.separator) return item;

                    // 1️⃣ ROOT permission check FIRST
                    if (item.permissionKey && !allowedKeys.has(item.permissionKey)) {
                        return null; // ❌ hide root + children
                    }

                    const copy = { ...item };

                    // 2️⃣ Filter children
                    if (copy.items?.length) {
                        copy.items = filterItems(copy.items);
                    }

                    // 3️⃣ If has children but none survived → hide root
                    if (copy.items && copy.items.length === 0) {
                        return null;
                    }

                    return copy;
                })
                .filter(Boolean);
        };

        // 4️⃣ Clean separators
        const cleaned = filterItems(this.model()).filter((item, i, arr) => {
            if (!item.separator) return true;
            return i !== 0 && i !== arr.length - 1;
        });

        if (!this.autoRouted && cleaned.length) {
            const firstRoute = this.findFirstRoute(cleaned);
            if (firstRoute) {
                this.autoRouted = true;
                queueMicrotask(() => {
                    this.router.navigate(firstRoute);
                });
            }
        }

        return cleaned;
    });

    private findFirstRoute(items: any[]): string[] | null {
        for (const item of items) {
            if (item.routerLink) {
                return item.routerLink;
            }

            if (item.items?.length) {
                const found = this.findFirstRoute(item.items);
                if (found) return found;
            }
        }
        return null;
    }
}

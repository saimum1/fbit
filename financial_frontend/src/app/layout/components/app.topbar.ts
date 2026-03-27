
import { Component, computed, ElementRef, HostListener, inject, OnInit, signal, ViewChild } from '@angular/core';
import { Router, RouterModule } from '@angular/router';

import { StyleClassModule } from 'primeng/styleclass';
import { LayoutService } from '@/layout/service/layout.service';
import { AppBreadcrumb } from './app.breadcrumb';
import { InputTextModule } from 'primeng/inputtext';
import { ButtonModule } from 'primeng/button';
import { IconFieldModule } from 'primeng/iconfield';
import { InputIconModule } from 'primeng/inputicon';
import { RippleModule } from 'primeng/ripple';
import { BadgeModule } from 'primeng/badge';
import { OverlayBadgeModule } from 'primeng/overlaybadge';
import { AvatarModule } from 'primeng/avatar';
import { FormsModule } from '@angular/forms';
import { AuthService } from '@/pages/auth/AuthGurd/auth.service';
import { UserStore } from '@/pages/auth/AuthGurd/userinfo/user.service';
import { buildFileUrl } from '@/module/usermanagement/profile/imagebuilder';
import { Dialog } from 'primeng/dialog';
import { ProfileComponent } from '@/module/usermanagement/profile/profile';
import { AppStateService } from '@/pages/auth/app-state.service';
import { Select } from "primeng/select";

@Component({
    selector: '[app-topbar]',
    standalone: true,
    imports: [
    RouterModule,
    FormsModule,
    StyleClassModule,
    InputTextModule,
    ButtonModule,
    IconFieldModule,
    InputIconModule,
    RippleModule,
    BadgeModule,
    OverlayBadgeModule,
    AvatarModule,
    Dialog,
    ProfileComponent,
    Select
],
    template: `
        <div class="custom-topbar">
            <!-- Left Section -->
            <div class="topbar-left">
                <a [routerLink]="['/']" class="brand-link" (click)="goHome()">
                    <span class="brand-text">FINANCIALBIT</span>
                </a>

                @if(isDashboard === false) {
                <a #menubutton class="menu-toggle" (click)="onMenuButtonClick()" tabindex="0">
                    <i class="pi pi-chevron-right"></i>
                </a>
                }

                <img class="brand-logo" src="/layout/images/logo-white.svg" alt="logo" />
                
                <a [routerLink]="['/']" class="mobile-brand-link">
                    <img src="assets/images/unifillgrouplogo.png" alt="logo" />
                </a>
            </div>





            <div class="topbar-left">
               <ul class="topbar-menu">

                    <li class="flex gap-1 justify-center items-center 
                        text-yellow-300 hover:text-gray-400 
                        hover:bg-gray-700 
                        px-3 py-2 rounded-md
                        cursor-pointer transition-all duration-200" style="color: #FFFF00;">
                        <i class="pi pi-cog"></i>
                        <span>Settings</span>
                    </li>


                     <li class="flex gap-1 justify-center items-center 
                        text-yellow-300 hover:text-gray-400 
                        hover:bg-gray-700 
                        px-3 py-2 rounded-md
                        cursor-pointer transition-all duration-200" style="color: #FFFF00;">
                        <i class="pi pi-shopping-bag"></i>
                        <span>Plan</span>
                    </li>



                    <li class="flex gap-1 justify-center items-center 
                        text-yellow-300 hover:text-gray-400 
                        hover:bg-gray-700 
                        px-3 py-2 rounded-md
                        cursor-pointer transition-all duration-200" style="color: #fdfdfdFF;">
                        <i class="pi pi-users"></i>
                        <span>People</span>

                    </li>


                <li class="flex gap-1 justify-center items-center 
                        text-yellow-300 hover:text-gray-400 
                        hover:bg-gray-700 
                        px-3 py-2 rounded-md
                        cursor-pointer transition-all duration-200" style="color: #fdfdfdFF;">
                        <i class="pi pi-chart-pie"></i>
                        <span>Dashboard</span>

                    </li>



                    <li class="flex gap-1 justify-center items-center 
                        text-yellow-300 hover:text-gray-400 
                        hover:bg-gray-700 
                        px-3 py-2 rounded-md
                        cursor-pointer transition-all duration-200" style="color: #fdfdfdFF;">
                        <i class="pi pi-file"></i>
                        <span>Reports</span>

                    </li>


                     <li class="flex gap-1 justify-center items-center 
                        text-yellow-300 hover:text-gray-400 
                        hover:bg-gray-700 
                        px-3 py-2 rounded-md
                        cursor-pointer transition-all duration-200" style="color: #fdfdfdFF;">
                        <i class="pi pi-clock"></i>
                        <span>Timeline</span>

                    </li>



                    <li class="flex gap-1 justify-center items-center 
                        text-yellow-300 hover:text-gray-400 
                        hover:bg-gray-700 
                        px-3 py-2 rounded-md
                        cursor-pointer transition-all duration-200" style="color: #fdfdfdFF;">
                        <i class="pi pi-database"></i>
                        <span>Data Feeding</span>

                    </li>



                      <li class="flex gap-1 justify-center items-center 
                        text-yellow-300 hover:text-gray-400 
                        hover:bg-gray-700 
                        px-3 py-2 rounded-md
                        cursor-pointer transition-all duration-200" style="color: #fdfdfdFF;">
                        <i class="pi pi-download"></i>
                        <span>Dwonlaod Document</span>

                    </li>


                       <li class="flex gap-1 justify-center items-center 
                        text-yellow-300 hover:text-gray-400 
                        hover:bg-gray-700 
                        px-3 py-2 rounded-md
                        cursor-pointer transition-all duration-200" style="color: #fdfdfdFF;">
                        <i class="pi pi-user-plus"></i>
                        <span>Share</span>

                    </li>
                    <!-- Notification -->

                       <li >
                      <p-select
                      [options]="workspaces"
                      class="!h-[2rem] flex item-center justify-center"
                        placeholder="Unifill Group"
                        ></p-select>
                            </li>


                  <li  class="flex gap-1 justify-center items-center 
                        text-yellow-300 hover:text-gray-400 
                        hover:bg-gray-700 
                        px-3 py-2 rounded-md
                        cursor-pointer transition-all duration-200" style="color: #fdfdfdFF;;">
                        <i class="pi pi-sliders-v"></i>
                        <span>Control Panel</span>
                    </li>
                </ul>
            </div>

    
            <div class="topbar-right">
                <ul class="topbar-menu">

                   

                    <li class="menu-item" (click)="showRightMenu()">
                        <i class="pi pi-bell"></i>
                    </li>

                    <li class="profile-item" #profileTrigger (click)="toggleProfileMenu($event)">
                        <span class="profile-name">{{ name }}</span>
                        <p-avatar styleClass="avatar-img">
                            <img [src]="imageUrl" alt="Profile" />
                        </p-avatar>

                      
                        <div class="profile-dropdown" [class.active]="isProfileMenuOpen()">
                            <ul>
                                <li>
                                    <a (click)="openProfileDialog()">
                                        <i class="pi pi-user"></i>
                                        <span>Profile</span>
                                    </a>
                                </li>
                                <li>
                                    <a (click)="onConfigButtonClick()">
                                        <i class="pi pi-cog"></i>
                                        <span>Settings</span>
                                    </a>
                                </li>
                                <li class="divider"></li>
                                <li>
                                    <a (click)="onLogout()">
                                        <i class="pi pi-power-off"></i>
                                        <span>Log out</span>
                                    </a>
                                </li>
                            </ul>
                        </div>
                    </li>
                </ul>
            </div>
        </div>

        <p-dialog 
            header="Profile Information" 
            [(visible)]="showProfilePage" 
            [modal]="true" 
            [style]="{ width: '95vw' }" 
            [closable]="true">
            <app-profile></app-profile>
        </p-dialog>
    `,
    styles: `
        :host {
            display: block;
            width: 100%;
        }

        /* --- Topbar Container --- */
        .custom-topbar {
            background-color: #504f50;
            height: 3rem;
            display: flex;
            align-items: center;
            justify-content: space-between;
            padding: 0 1.5rem;
            color: #ffffff;
            box-shadow: 0 2px 4px rgba(0,0,0,0.1);
            position: relative;
            z-index: 1000;
        }

        /* --- Left Section --- */
        .topbar-left {
            display: flex;
            align-items: center;
            gap: 1rem;
            height: 100%;
        }

        .brand-link {
            text-decoration: none;
            display: flex;
            align-items: center;
        }

        .brand-text {
            color: #05f82d;
            font-family: 'Source Sans Pro', sans-serif;
            font-size: 1.25rem;
            font-weight: bold;
            letter-spacing: 0.5px;
        }

        .menu-toggle {
            cursor: pointer;
            display: flex;
            align-items: center;
            justify-content: center;
            padding: 0.25rem;
            border-radius: 4px;
            transition: background-color 0.2s;
        }

        .menu-toggle:hover {
            background-color: rgba(255, 255, 255, 0.1);
        }

        .brand-logo {
            height: 1.5rem;
            display: none; /* Hidden by default, show if needed */
        }

        .mobile-brand-link {
            display: none; /* Adjust with media queries if needed */
        }
        
        .mobile-brand-link img {
            height: 1.5rem;
        }

        /* --- Right Section --- */
        .topbar-right {
            display: flex;
            align-items: center;
            height: 100%;
        }

        .topbar-menu {
            list-style: none;
            padding: 0;
            margin: 0;
            display: flex;
            align-items: center;
            height: 100%;
            gap: 0.5rem;
        }

        .menu-item {
            cursor: pointer;
            padding: 0.5rem;
            border-radius: 50%;
            display: flex;
            align-items: center;
            justify-content: center;
            transition: background-color 0.2s;
        }

         .menu-item:hover {
            background-color: rgba(255, 255, 255, 0.15);
            color:#FFFF00;
        }


     

        /* --- Profile Section --- */
        .profile-item {
            position: relative;
            display: flex;
            align-items: center;
            gap: 0.75rem;
            cursor: pointer;
            padding: 0.25rem 0.5rem;
            border-radius: 0.25rem;
            transition: background-color 0.2s;
            height: 100%;
        }

        .profile-item:hover {
            background-color: rgba(255, 255, 255, 0.1);
        }

        .profile-name {
            font-weight: 500;
            font-size: 0.9rem;
            color: #ffffff;
            max-width: 150px;
            white-space: nowrap;
            overflow: hidden;
            text-overflow: ellipsis;
        }

        /* PrimeNG Avatar Override */
        :host ::ng-deep .avatar-img {
            width: 2rem !important;
            height: 2rem !important;
            border-radius: 50%;
            overflow: hidden;
            border: 2px solid rgba(255,255,255,0.2);
        }

        :host ::ng-deep .avatar-img img {
            width: 100%;
            height: 100%;
            object-fit: cover;
        }

        /* --- Dropdown Menu --- */
        .profile-dropdown {
            position: absolute;
            top: 100%;
            right: 0;
            margin-top: 0.5rem;
            background-color: #ffffff;
            border-radius: 0.5rem;
            box-shadow: 0 4px 15px rgba(0, 0, 0, 0.15);
            min-width: 12rem;
            padding: 0.5rem;
            z-index: 1100;
            
            /* Hidden State */
            opacity: 0;
            visibility: hidden;
            transform: translateY(-10px);
            transition: all 0.2s ease-in-out;
        }

        .profile-dropdown.active {
            opacity: 1;
            visibility: visible;
            transform: translateY(0);
        }

        .profile-dropdown ul {
            list-style: none;
            padding: 0;
            margin: 0;
        }

        .profile-dropdown li a {
            display: flex;
            align-items: center;
            gap: 0.75rem;
            padding: 0.65rem 0.75rem;
            border-radius: 0.375rem;
            color: #333;
            cursor: pointer;
            transition: background-color 0.15s;
            font-size: 0.875rem;
        }

        .profile-dropdown li a:hover {
            background-color: #f3f4f6;
        }

        .profile-dropdown li a i {
            font-size: 0.9rem;
            color: #666;
        }

        .divider {
            height: 1px;
            background-color: #e5e7eb;
            margin: 0.5rem 0;
        }

        /* --- Responsive Adjustments --- */
        @media (max-width: 768px) {
            .profile-name {
                display: none; /* Hide name on mobile */
            }
            .brand-text {
                font-size: 1rem;
            }
        }
    `
})
export class AppTopbar implements OnInit {
    userStore = inject(UserStore);
    public name = this.userStore?.user()?.user.fullName;
    public userData = this.userStore.user();
    public isDashboard = this.userStore.isDashboard();
    imageUrl = buildFileUrl(this.userData?.user?.photoUrl || '');
    layoutService = inject(LayoutService);
    showProfilePage: boolean = false;
    // Signal for dropdown state
    isProfileMenuOpen = signal(false);

    workspaces=[{
        label:'Unifill Group',
        value:1
    },
    {
        label:'Workspace 2',
        value:2
    }]

    ngOnInit() {
        console.log('topbar user info', this.userStore.user() !== null ? this.userStore.user() : null);
        console.log("dahbaord trur",this.isDashboard)
    }

    isDarkTheme = computed(() => this.layoutService.isDarkTheme());

    @ViewChild('menubutton') menuButton!: ElementRef;

    // Toggle Dropdown
    toggleProfileMenu(event: MouseEvent) {
        event.stopPropagation(); // Prevent immediate closing from document click
        this.isProfileMenuOpen.update(v => !v);
    }

    goHome() {
        this.userStore.setDashboardState(true);
        }
    // Open Profile Dialog
    openProfileDialog() {
        this.isProfileMenuOpen.set(false);
        this.showProfilePage = true;
    }

    onMenuButtonClick() {
        this.layoutService.onMenuToggle();
    }

    showRightMenu() {
        this.layoutService.toggleRightMenu();
    }

    onConfigButtonClick() {
        this.isProfileMenuOpen.set(false);
        this.layoutService.showConfigSidebar();
    }

    toggleSearchBar() {
        this.layoutService.layoutState.update((value) => ({ ...value, searchBarActive: !value.searchBarActive }));
    }

    constructor(
        private auth: AuthService,
        private router: Router
    ) {}


   
    onLogout() {
        this.isProfileMenuOpen.set(false);
        this.auth.logout();
        this.router.navigate(['/auth/login']);
    }

     

    // Close dropdown when clicking outside
    @HostListener('document:click', ['$event'])
    onDocumentClick(event: MouseEvent) {
        // Check if the click is outside the profile item container
        // Note: Since we use signal, we only need to check if it's open to close it
        if (this.isProfileMenuOpen()) {
            this.isProfileMenuOpen.set(false);
        }
    }
}
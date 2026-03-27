import { Component, computed, Renderer2, ViewChild } from '@angular/core';
import { CommonModule } from '@angular/common';
import { NavigationEnd, Router, RouterModule } from '@angular/router';
import { filter, Subscription } from 'rxjs';
import { AppTopbar } from './app.topbar';
import { AppSidebar } from './app.sidebar';
import { LayoutService } from '@/layout/service/layout.service';
import { AppConfigurator } from './app.configurator';
import { AppBreadcrumb } from '@/layout/components/app.breadcrumb';
import { AppFooter } from '@/layout/components/app.footer';
import { AppSearch } from '@/layout/components/app.search';
import { AppRightMenu } from '@/layout/components/app.rightmenu';
import { AuthService } from '@/pages/auth/AuthGurd/auth.service';

@Component({
    selector: 'app-layout',
    standalone: true,
    imports: [CommonModule, AppTopbar, AppSidebar, RouterModule, AppConfigurator, AppFooter, AppSearch, AppRightMenu],
    template: `
        <!-- <div class="layout-wrapper" [ngClass]="containerClass()">
            <div app-sidebar></div>
              <div style="display: flex;flex-direction: column;width: 100vw;">
                    <div app-topbar></div>
                        <div class="layout-content-wrapper">
                            <div class="layout-content-wrapper-inside">
                                <div class="layout-content">
                                    <div app-breadcrumb></div> 
                                    <router-outlet></router-outlet>
                                </div>
                                <div app-footer></div>
                            </div>
                        </div>
            </div>
            <app-configurator />
            <div app-search></div>
            <div app-rightmenu></div>
            <div class="layout-mask animate-fadein"></div>
        </div> -->








        <!-- <div
            class="layout-wrapper flex h-screen overflow-hidden"
            [ngClass]="containerClass()"
            >
            <div app-sidebar class="flex-shrink-0"></div>
            <div class="flex flex-col flex-1 min-w-0">
                <div app-topbar class="flex-shrink-0"></div>
                <div class="flex flex-col flex-1 min-h-0">
                <div class="flex-1 min-h-0 overflow-y-auto rounded   p-4">
                    <router-outlet></router-outlet>
                </div>
                <div app-footer class="flex-shrink-0"></div>
                </div>
            </div>

            <app-configurator />
            <div app-search></div>
            <div app-rightmenu></div>
            <div class="layout-mask animate-fadein"></div>
            </div> -->


<div
    class="layout-wrapper flex h-screen w-screen overflow-hidden"
    [ngClass]="containerClass()"
>
    <!-- Main Container: Column Layout (Topbar on top, Body below) -->
    <div class="flex flex-col flex-1 min-w-0 h-full">
        
        <!-- 1. Top Bar: Full Width -->
        <div app-topbar class="flex-shrink-0 w-full"></div>
        
        <!-- 2. Body Container: Row Layout (Sidebar Left, Content Right) -->
        <!-- Changed from flex-col to flex-row (default) -->
        <div class="flex flex-1 min-h-0">
            
            <!-- Left Sidebar -->
            <!-- 'h-full' ensures it takes full height of the flex container -->
            <div app-sidebar class="h-full flex-shrink-0"></div>

            <!-- Right Side Wrapper: Holds Content and Footer -->
            <!-- 'flex-col' stacks Content and Footer vertically on the right side -->
            <div class="flex flex-col flex-1 min-w-0 min-h-0">
                
                <!-- Scrollable Content Area -->
                <div class="flex-1 overflow-y-auto p-4">
                    <router-outlet></router-outlet>
                </div>
                
                <!-- Footer -->
                <div app-footer class="flex-shrink-0"></div>
            </div>
            
        </div>
    </div>

    <!-- Global overlays -->
    <app-configurator />
    <div app-search></div>
    <div app-rightmenu></div>
    <div class="layout-mask animate-fadein"></div>

</div>


    `
})
export class AppLayout {
    overlayMenuOpenSubscription: Subscription;

    menuOutsideClickListener: any;

    menuScrollListener: any;
    private intervalId: any;

    @ViewChild(AppSidebar) appSidebar!: AppSidebar;

    @ViewChild(AppTopbar) appTopBar!: AppTopbar;

    constructor(
        public layoutService: LayoutService,
        public renderer: Renderer2,
        public router: Router,
        private auth: AuthService,
    ) {
        this.overlayMenuOpenSubscription = this.layoutService.overlayOpen$.subscribe(() => {
            if (!this.menuOutsideClickListener) {
                this.menuOutsideClickListener = this.renderer.listen('document', 'click', (event) => this.outsideClickListener(event));
            }
            if ((this.layoutService.isHorizontal() || this.layoutService.isSlim() || this.layoutService.isCompact()) && !this.menuScrollListener) {
                this.menuScrollListener = this.renderer.listen(this.appSidebar.menuContainer.nativeElement, 'scroll', (event) => {
                    if (this.layoutService.isDesktop()) {
                        this.hideMenu();
                    }
                });
            }
            if (this.layoutService.layoutState().staticMenuMobileActive) {
                this.blockBodyScroll();
            }
        });

        this.router.events.pipe(filter((event) => event instanceof NavigationEnd)).subscribe(() => {
            this.hideMenu();

            const container = document.querySelector('.layout-content-wrapper');
            if (container) {
                (container as HTMLElement).scrollTop = 0;
            }
        });
    }

    outsideClickListener(event: any) {
        if (this.isOutsideClicked(event)) {
            this.hideMenu();
        }
    }

    isOutsideClicked(event: any) {
        const sidebarEl = document.querySelector('.layout-sidebar');
        const topbarButtonEl = document.querySelector('.topbar-left > a');

        return !(sidebarEl?.isSameNode(event.target) || sidebarEl?.contains(event.target) || topbarButtonEl?.isSameNode(event.target) || topbarButtonEl?.contains(event.target));
    }

    hideMenu() {
        this.layoutService.layoutState.update((prev) => ({
            ...prev,
            overlayMenuActive: false,
            staticMenuMobileActive: false,
            menuHoverActive: false
        }));
        if (this.layoutService.isHorizontal()) {
            this.layoutService.onMenuStateChange({ key: '' });
        }

        if (this.menuOutsideClickListener) {
            this.menuOutsideClickListener();
            this.menuOutsideClickListener = null;
        }

        if (this.menuScrollListener) {
            this.menuScrollListener();
            this.menuScrollListener = null;
        }

        this.unblockBodyScroll();
    }

    blockBodyScroll(): void {
        if (document.body.classList) {
            document.body.classList.add('blocked-scroll');
        } else {
            document.body.className += ' blocked-scroll';
        }
    }

    unblockBodyScroll(): void {
        if (document.body.classList) {
            document.body.classList.remove('blocked-scroll');
        } else {
            document.body.className = document.body.className.replace(new RegExp('(^|\\b)' + 'blocked-scroll'.split(' ').join('|') + '(\\b|$)', 'gi'), ' ');
        }
    }

    containerClass = computed(() => {
        const layoutConfig = this.layoutService.layoutConfig();
        const layoutState = this.layoutService.layoutState();

        return {
            'layout-overlay': layoutConfig.menuMode === 'overlay',
            'layout-static': layoutConfig.menuMode === 'static',
            'layout-slim': layoutConfig.menuMode === 'slim',
            'layout-horizontal': layoutConfig.menuMode === 'horizontal',
            'layout-compact': layoutConfig.menuMode === 'compact',
            'layout-reveal': layoutConfig.menuMode === 'reveal',
            'layout-drawer': layoutConfig.menuMode === 'drawer',
            'layout-overlay-active': layoutState.overlayMenuActive || layoutState.staticMenuMobileActive,
            'layout-mobile-active': layoutState.staticMenuMobileActive,
            'layout-static-inactive': layoutState.staticMenuDesktopInactive && layoutConfig.menuMode === 'static',
            'layout-sidebar-active': layoutState.sidebarActive,
            'layout-sidebar-anchored': layoutState.anchored
        };
    });





    ngOnInit() {
    // Periodically check token every 1s (or use storage event)
    this.intervalId = setInterval(() => {
      if (!this.auth.checkToken()) {
        // Token deleted → redirect to login
        this.router.navigate(['/auth/login']);
      }
    }, 1000);

    // Optional: also detect storage changes (other tabs)
    window.addEventListener('storage', (event) => {
      if (event.key === 'auth_token' && !event.newValue) {
        this.router.navigate(['/auth/login']);
      }
    });
  }

    ngOnDestroy() {
         clearInterval(this.intervalId);
        if (this.overlayMenuOpenSubscription) {
            this.overlayMenuOpenSubscription.unsubscribe();
        }

        if (this.menuOutsideClickListener) {
            this.menuOutsideClickListener();
        }
    }
}

import { style } from '@angular/animations';
import { Component, computed, ElementRef, ViewChild } from '@angular/core';
import { AppMenu } from './app.menu';
import { LayoutService } from '@/layout/service/layout.service';
import { RouterModule } from '@angular/router';
import { AppTopbar } from '@/layout/components/app.topbar';


@Component({
    selector: '[app-sidebar]',
    standalone: true,
    imports: [AppMenu, RouterModule, AppTopbar],
    template: ` <div
    
    style="height: calc(100vh - 50px) !important;"
    class="layout-sidebar" (mouseenter)="onMouseEnter()" (mouseleave)="onMouseLeave()" >
          
    
    
    <!-- <div class="sidebar-header">
            <a class="logo" [routerLink]="['/']">
              <span class="app-name">
        
                <img src="assets/images/unifillgrouplogo.png" alt="logo" class="inline-block w-[100%] h-6 "/>
           
              </span>
              </a
              >
              <button class="layout-sidebar-anchor z-2" type="button" (click)="anchor()"></button>
            </div> -->
        
            <div #menuContainer class="layout-menu-container">
              <div app-menu></div>
            </div>
            @if (isHorizontal() && !layoutService.isMobile()) {
              <div app-topbar></div>
            }
          </div>`
})
export class AppSidebar {
    timeout: any = null;

    isHorizontal = computed(() => this.layoutService.isHorizontal());

    isDarkTheme = computed(() => this.layoutService.isDarkTheme());

    @ViewChild('menuContainer') menuContainer!: ElementRef;

    constructor(
        public layoutService: LayoutService,
        public el: ElementRef
    ) {}

    onMouseEnter() {
        if (!this.layoutService.layoutState().anchored) {
            if (this.timeout) {
                clearTimeout(this.timeout);
                this.timeout = null;
            }

            this.layoutService.layoutState.update((state) => {
                if (!state.sidebarActive) {
                    return {
                        ...state,
                        sidebarActive: true
                    };
                }
                return state;
            });
        }
    }

    onMouseLeave() {
        if (!this.layoutService.layoutState().anchored) {
            if (!this.timeout) {
                this.timeout = setTimeout(() => {
                    this.layoutService.layoutState.update((state) => {
                        if (state.sidebarActive) {
                            return {
                                ...state,
                                sidebarActive: false
                            };
                        }
                        return state;
                    });
                }, 300);
            }
        }
    }

    anchor() {
        this.layoutService.layoutState.update((state) => ({
            ...state,
            anchored: !state.anchored
        }));
    }
}

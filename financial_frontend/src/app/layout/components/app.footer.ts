import {Component, computed, inject} from '@angular/core';
import {LayoutService} from '@/layout/service/layout.service';

@Component({
    selector: '[app-footer]',
    standalone: true,
    template: `
        <div class="layout-footer">
            <div class="footer-logo-container">
              
            </div>
            <span class="footer-copyright">&#169;All rights reserved to the Developers.</span>
        </div>
    `
})
export class AppFooter {
    layoutService = inject(LayoutService);

    isDarkTheme = computed(() => this.layoutService.isDarkTheme());
}

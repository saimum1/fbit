import { Component, inject, OnInit } from '@angular/core';
import { Router } from '@angular/router';
import { FaIconLibrary, FaIconComponent } from '@fortawesome/angular-fontawesome';
import { faChartLine, faChartPie, faUsers, faSwatchbook, faDollarSign, faGear, IconDefinition } from '@fortawesome/free-solid-svg-icons';
import { UserStore } from '@/pages/auth/AuthGurd/userinfo/user.service';
import { Dialog } from "primeng/dialog";
import { PlanMasterPage } from "../Finbit/PlanPage/plan-master-page/plan-master-page";
import { HttpClient } from '@angular/common/http';
import { environment } from 'src/environments/environment';

interface DashboardCard {
  id: number;
  title: string;
  icon: IconDefinition;
  route: string;
  color: string;
}

@Component({
  selector: 'app-landingdashboard',
  standalone: true,
  imports: [Dialog, PlanMasterPage],
  templateUrl: './landingdashboard.html',
  styleUrl: './landingdashboard.scss'
})
// export class Landingdashboard implements OnInit {
//   private userStore = inject(UserStore);

//   private router = inject(Router);

//   private colors = ['#3b82f6', '#ec4899', '#8b5cf6', '#6366f1', '#10b981', '#f59e0b'];

//   cards: DashboardCard[] = [];
//   showPlandialog = false;

//   ngOnInit() {
//     const projects = this.userStore.user()?.userContext?.Projects || [];

//     if (projects.length === 0) {
//       // No projects, maybe redirect to /unauthorized or logout
//       this.router.navigate(['/']);
//       return;
//     }

//     if (projects.length === 1) {
//       // Only one project → skip dashboard
//       const project = projects[0];
//       this.userStore.setCurrentProject(project.Id);
//       const route = this.getProjectRoute(project.ProjectName);
//       this.router.navigate([route]);
//       return;
//     }

//     // Multiple projects → show dashboard
//     this.cards = projects.map((p, i) => ({
//       id: p.Id,
//       title: p.ProjectName,
//       icon: this.getProjectIcon(p.ProjectName),
//       route: this.getProjectRoute(p.ProjectName),
//       color: this.colors[i % this.colors.length]
//     }));
//   }

//   navigateTo(card: DashboardCard) {
//     this.userStore.setCurrentProject(card.id);
//        this.userStore.setDashboardState(false);
//     this.router.navigate([card.route]);
//   }

//   private getProjectIcon(name: string) {
//     name = name.toLowerCase();
//     if (name.includes('machine')) return faChartLine;
//     if (name.includes('check')) return faChartPie;
//     if (name.includes('user')) return faUsers;
//     if (name.includes('yarn')) return faSwatchbook;
//     if (name.includes('finbit')) return faDollarSign;
//     return faGear;
//   } 




//   private getProjectRoute(name: string): string {
//     if (name.toLowerCase().includes('machine')) return '/machine';
//     if (name.toLowerCase().includes('check')) return '/bomcheck';
//     if (name.toLowerCase().includes('user')) return '/user';
//     if (name.toLowerCase().includes('yarn')) return '/yarn';
//     if (name.toLowerCase().includes('finbit')) return '/finbit';
//     if (name.toLowerCase().includes('gpq')) return '/gpq';
//     return '/';
//   }




//   openPlanTab() {
//     this.showPlandialog = true;
//   }
// }






export class Landingdashboard implements OnInit {
  private userStore = inject(UserStore);
  private router = inject(Router);
  private http = inject(HttpClient);

  private colors = ['#3b82f6', '#ec4899', '#8b5cf6', '#6366f1', '#10b981', '#f59e0b'];

  cards: DashboardCard[] = [];
  showPlandialog = false;
  apiUrl = environment.productionApiUrl ;
  ngOnInit() {
    this.loadProjects();
  }

      private loadProjects() {
      

        this.http.get<any>(this.apiUrl+ '/api/v1/permissions/projectsbyfinbit').subscribe({
          next: (res) => {
            console.log("response for landing daashboard",res)
            if (!res.success || !res.data || res.data.length === 0) {
              this.router.navigate(['/']);
              return;
            }

                  const projects = res.data;
                  console.log("projectsss",projects)
              //       if (projects.length === 1) {
              //   const project = projects[0];
              //   this.userStore.setCurrentProject(project.id);   // lowercase
              //   const route = this.getProjectRoute(project.name); // lowercase
              //   this.router.navigate([route]);
              //   return;
              // }


                  // Multiple projects → show dashboard cards
                      this.cards = projects.map((p: any, i: number) => ({
                        id: p.id,           // use lowercase
                        title: p.shortName,
                        icon: this.getProjectIcon(p.name),
                        route: this.getProjectRoute(p.name),
                     
                      }));
                        },
                      error: (err) => {
                        console.error('Error fetching projects', err);
                        this.router.navigate(['/']); // fallback
                      }
                    });
                  }



      navigateTo(card: DashboardCard) {
        this.userStore.setCurrentProject(card.id);
        this.userStore.setDashboardState(false);
        this.router.navigate([card.route]);
      }

      private getProjectIcon(name: string) {
        name = name.toLowerCase();
        if (name.includes('machine')) return faChartLine;
        if (name.includes('check')) return faChartPie;
        if (name.includes('user')) return faUsers;
        if (name.includes('yarn')) return faSwatchbook;
        if (name.includes('finbit')) return faDollarSign;
        // if (name.includes('aman')) return faDollarSign;
        return faGear;
      }

      private getProjectRoute(name: string): string {
        name = name.toLowerCase();
        if (name.includes('machine')) return '/machine';
        if (name.includes('check')) return '/bomcheck';
        if (name.includes('user')) return '/user';
        if (name.includes('yarn')) return '/yarn';
        if (name.includes('finbit')) return '/finbit';
        // if (name.includes('aman')) return '/finbit';
        if (name.includes('gpq')) return '/gpq';
        return '/';
      }

      openPlanTab() {
        this.showPlandialog = true;
      }
}

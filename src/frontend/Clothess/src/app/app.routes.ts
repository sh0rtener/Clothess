import { Routes } from '@angular/router';
import { LandingComponent } from '../pages/landing/landing.component';
import { AdminClothesPage } from '../pages/admin-clothes-page/admin-clothes-page.component';

export const routes: Routes = [
    {
        path: '',
        component: LandingComponent,
        title: 'Clothess. | Главная'
    },
    {
        path: 'admin/clothes',
        component: AdminClothesPage,
        title: 'Clothes. Админ панель| Каталог товаров.'
    }
];

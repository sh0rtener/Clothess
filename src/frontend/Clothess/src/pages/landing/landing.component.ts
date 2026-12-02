import { afterNextRender, Component, inject, signal } from "@angular/core";
import { PrimaryButtonComponent } from "../../shared/ui/button/button.component";
import { ClothesApiService } from "../../entities/clothes/api/clothes.service";
import { Clothes } from "../../entities/clothes/model/clothes.model";
import { ClothesListComponent } from "../../widgets/clothes-list/ui/clothes-list.component";
import {  ClothesFilterComponent } from "../../widgets/clothes-filter/ui/clothes-filter.component";
import { ClothesFilter } from "../../entities/clothes/api/clothes-filter.model";

@Component({
    selector: 'app-landing-page',
    templateUrl: './landing.component.html',
    styleUrl: './landing.component.scss',
    imports: [PrimaryButtonComponent, ClothesListComponent, ClothesFilterComponent]
})

export class LandingComponent {
    private readonly clothesApi = inject(ClothesApiService);
    readonly clothes = signal<Clothes[]>([]);

    constructor() {
        afterNextRender(() => {
            this.loadClothes();
        })
    }

    private loadClothes() {
        this.clothesApi.getClothesList({ limit: 10, offset: 0 }).subscribe({
            next: response => {
                this.clothes.set(response.data ?? [])
            },
            error: e => {

            }
        })
    }

    private onFilterChanged(filter: ClothesFilter) {
        this.clothesApi.getClothesList(filter).subscribe({
            next: response => {
                this.clothes.set(response.data ?? [])
            },
            error: e => {

            }
        })
    }

}
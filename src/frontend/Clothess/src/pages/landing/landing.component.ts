import { afterNextRender, Component, inject, signal } from "@angular/core";
import { PrimaryButtonComponent } from "../../shared/ui/button/button.component";
import { ClothesApiService } from "../../entities/clothes/api/clothes.service";
import { Clothes } from "../../entities/clothes/model/clothes.model";
import { ClothesListComponent } from "../../widgets/clothes-list/ui/clothes-list.component";
import { ClothesFilter } from "../../widgets/clothes-filter/ui/clothes-filter.component";

@Component({
    selector: 'app-landing-page',
    templateUrl: './landing.component.html',
    styleUrl: './landing.component.scss',
    imports: [PrimaryButtonComponent, ClothesListComponent, ClothesFilter]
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
                console.log(response.data)
            },
            error: e => {

            }
        })
    }

}
import { Component, model } from "@angular/core";
import { Clothes, getImageUrl } from "../../model/clothes.model";
import { CurrencyPipe } from "../../model/money-pipe";

@Component({
    selector: 'app-clothes-card',
    templateUrl: './clothes-card.component.html',
    styleUrl: './clothes-card.component.scss',
    imports: [CurrencyPipe]
})
export class ClothesCardComponent {
    clothes = model.required<Clothes>();

    getImageUrl() {
        let img = this.clothes().images[0];
        return getImageUrl(img);
    }
}
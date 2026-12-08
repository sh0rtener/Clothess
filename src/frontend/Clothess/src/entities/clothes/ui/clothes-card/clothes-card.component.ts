import { Component, EventEmitter, model, Output } from "@angular/core";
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
    @Output() buttonClick = new EventEmitter<MouseEvent>();

    getImageUrl() {
        let img = this.clothes().images[0];
        return getImageUrl(img);
    }
}
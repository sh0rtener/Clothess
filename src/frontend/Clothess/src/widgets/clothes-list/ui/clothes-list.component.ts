import { Component, model } from "@angular/core";
import { Clothes } from "../../../entities/clothes/model/clothes.model";
import { ClothesCardComponent } from "../../../entities/clothes/ui";

@Component({
    selector: 'app-clothes-list',
    templateUrl: './clothes-list.component.html',
    styleUrl: './clothes-list.component.scss',
    imports: [ClothesCardComponent]
})
export class ClothesListComponent {
    clothesList = model.required<Clothes[]>();
}
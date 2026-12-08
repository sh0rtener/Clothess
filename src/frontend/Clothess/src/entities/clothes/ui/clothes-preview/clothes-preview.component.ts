import { Component, inject, input, model, OnInit } from "@angular/core";
import { Clothes, getImageUrl } from "../../model/clothes.model";
import { ClothesColor } from "../../model/clothes-color.model";
import { ClothesGender } from "../../model/clothes-gender.model";
import { ClothesSize } from "../../model/clothes-size.model";
import { ClothesType } from "../../model/clothes-type.model";
import { CurrencyType } from "../../model/currency-type.model";
import { PrimaryButtonComponent } from "../../../../shared/ui/button/button.component";
import { CurrencyPipe } from "../../model/money-pipe";
import { ClothesApiService } from "../../api/clothes.service";
import { EnumNamePipe } from "../../../../shared/pipes/enum-name.pipe";
import { toObservable, toSignal } from "@angular/core/rxjs-interop";
import { map, switchMap } from "rxjs";

@Component({
    selector: 'app-clothes-preview',
    templateUrl: './clothes-preview.component.html',
    styleUrl: './clothes-preview.component.scss',
    imports: [PrimaryButtonComponent, CurrencyPipe, EnumNamePipe]
})
export class ClothesPreviewComponent {
    protected readonly ClothesColor = ClothesColor;
    protected readonly ClothesGender = ClothesGender;
    protected readonly ClothesSize = ClothesSize;
    protected readonly ClothesType = ClothesType;

    id = input.required<number>();
    private clothesService = inject(ClothesApiService)

    clothes = toSignal(
        toObservable(this.id).pipe(
            switchMap(id => this.clothesService.getClothes(id)),
            map(x => x.data ?? null)
        ),
        { initialValue: null }
    );


    getImageUrl() {
        let img = this.clothes()?.images[0];
        return getImageUrl(img);
    }
}
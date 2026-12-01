import { Pipe, PipeTransform } from "@angular/core";
import { CurrencyType } from "./currency-type.model";

@Pipe({
    name: 'currencyPipe',
    standalone: true
}
)
export class CurrencyPipe implements PipeTransform {
    transform(value: CurrencyType) {
        switch (value) {
            case CurrencyType.Rub:
                return 'руб.'
            case CurrencyType.Usd:
                return 'usd.'
        }
    }

}
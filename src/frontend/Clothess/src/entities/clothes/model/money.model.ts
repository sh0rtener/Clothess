import { CurrencyType } from "./currency-type.model";

export interface Money {
    cost: number;
    currency: CurrencyType
}
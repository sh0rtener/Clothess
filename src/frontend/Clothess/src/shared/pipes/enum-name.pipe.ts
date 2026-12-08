import { Pipe, PipeTransform } from "@angular/core";

@Pipe({
    name: 'enumName',
    standalone: true
})
export class EnumNamePipe implements PipeTransform {
    transform(value: number, enumType: any): string {
        return enumType[value];
    }
}
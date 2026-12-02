import { ChangeDetectorRef, Component, forwardRef, inject, input } from '@angular/core';
import {
    AbstractControl,
    ControlValueAccessor,
    NG_VALUE_ACCESSOR
} from '@angular/forms';

export interface SelectOption {
    label: string;
    value: string | number;
}

@Component({
    selector: 'app-select',
    templateUrl: './select.component.html',
    styleUrl: './select.component.scss',
    providers: [
        {
            provide: NG_VALUE_ACCESSOR,
            useExisting: forwardRef(() => SelectComponent),
            multi: true
        }
    ]
})
export class SelectComponent implements ControlValueAccessor {
    label = input<string>();
    placeholder = input<string>('Выберите значение');
    id = input.required<string>();
    disabled = input<boolean>(false);
    options = input<SelectOption[]>([]);

    control = input<AbstractControl | null>(null);

    value = '';
    isDisabled = false;

    private onChange = (value: string | number) => { };
    onTouched = () => { };
    private cdr = inject(ChangeDetectorRef);

    onSelect(event: Event): void {
        const select = event.target as HTMLSelectElement;

        const option = this.options().find(
            x => String(x.value) === select.value
        );

        if (!option) return;

        this.value = String(option.value);
        this.onChange(option.value);
    }

    writeValue(value: string | null): void {
        this.value = value ?? ''
        this.cdr.markForCheck();;
    }

    registerOnChange(fn: (value: string | number) => void): void {
        this.onChange = fn;
    }

    registerOnTouched(fn: () => void): void {
        this.onTouched = fn;
    }

    setDisabledState(isDisabled: boolean): void {
        this.isDisabled = isDisabled;
    }

    errorMessage(): string | null {
        const errors = this.control()?.errors;

        if (!errors) {
            return null;
        }

        if (errors['required']) {
            return 'Поле обязательно';
        }

        return 'Некорректное значение';
    }
}
import { afterNextRender, Component, computed, inject, signal } from "@angular/core";
import { PrimaryButtonComponent } from "../../shared/ui/button/button.component";
import { ClothesApiService } from "../../entities/clothes/api/clothes.service";
import { Clothes } from "../../entities/clothes/model/clothes.model";
import { ClothesListComponent } from "../../widgets/clothes-list/ui/clothes-list.component";
import { ClothesFilterComponent } from "../../widgets/clothes-filter/ui/clothes-filter.component";
import { ClothesFilter } from "../../entities/clothes/api/clothes-filter.model";
import { ModalComponent } from "../../shared/ui/modal/modal.component";
import { ClothesPreviewComponent } from "../../entities/clothes/ui/clothes-preview/clothes-preview.component";

@Component({
    selector: 'app-landing-page',
    templateUrl: './landing.component.html',
    styleUrl: './landing.component.scss',
    imports: [PrimaryButtonComponent, ClothesListComponent, ClothesFilterComponent, ModalComponent, ClothesPreviewComponent]
})

export class LandingComponent {
    isCardActive = false;
    selectedClothesId = signal<number | null>(1);
    selectedId = 0;

    private readonly clothesApi = inject(ClothesApiService);
    readonly clothes = signal<Clothes[]>([]);

    readonly pageSize = 5;
    readonly currentPage = signal(1);
    readonly totalItems = signal(0);

    private readonly activeFilter = signal<ClothesFilter>({
        name: undefined,
        limit: this.pageSize,
        offset: 0
    });

    readonly totalPages = computed(() =>
        Math.ceil(this.totalItems() / this.pageSize)
    );

    readonly paginationItems = computed((): (number | '...')[] => {
        const total = this.totalPages();
        const current = this.currentPage();

        if (total <= 7) {
            return Array.from({ length: total }, (_, i) => i + 1);
        }

        const pages = new Set<number>([
            1,
            total,
            current - 1,
            current,
            current + 1
        ]);

        const sorted = [...pages]
            .filter(page => page >= 1 && page <= total)
            .sort((a, b) => a - b);

        const result: (number | '...')[] = [];

        for (let i = 0; i < sorted.length; i++) {
            if (i > 0 && sorted[i] - sorted[i - 1] > 1) {
                result.push('...');
            }

            result.push(sorted[i]);
        }

        return result;
    });


    constructor() {
        afterNextRender(() => {
            this.loadClothes();
        })
    }

    private loadClothes() {

        const filter = this.activeFilter();
        this.clothesApi.getClothesList({
            ...filter,
            limit: this.pageSize,
            offset: (this.currentPage() - 1) * this.pageSize
        }).subscribe({
            next: response => {
                this.clothes.set(response.data ?? [])
                this.clothesApi.getClothesListCount(filter).subscribe(x => { this.totalItems.set(x.data || 0) })
            },
            error: e => {

            }
        })
    }

    onFilterChanged(filter: ClothesFilter): void {
        this.activeFilter.set(filter);
        this.currentPage.set(1);

        this.loadClothes();
    }

    changePage(page: number | '...'): void {
        if (page === '...' || page < 1 || page > this.totalPages()) {
            return;
        }

        if (page === this.currentPage()) {
            return;
        }

        this.currentPage.set(page);
        this.loadClothes();
    }

    previousPage(): void {
        this.changePage(this.currentPage() - 1);
    }

    nextPage(): void {
        this.changePage(this.currentPage() + 1);
    }

    showProduct(id: number) {
        this.selectedId = id;
        this.isCardActive = true;
        this.selectedClothesId.set(id);
    }

    scrollToCatalog() {
        document.getElementById('#catalog')?.scrollIntoView({
            behavior: 'smooth',
            block: 'start'
        });
    }
}
import { computed, inject, Service, signal } from "@angular/core";
import { rxResource } from "@angular/core/rxjs-interop";
import { switchMap, timer } from "rxjs";

import { AliensClient } from "../../../../web-api-client";

interface AlienFilters {
    name: string | null;
    cr: string | null;
    type: string | null;
    environment: string | null;
};

@Service()
export class AliensService {
    private aliensClient = inject(AliensClient);

    private readonly _filters = signal<AlienFilters>({
        name: null,
        cr: null,
        type: null,
        environment: null,
    });
    
    private readonly _paging = signal({ offset: 0, limit: 25 });

    readonly filters = this._filters.asReadonly();

    private readonly resource = rxResource({
        params: () => ({ ...this._filters(), ...this._paging() }),
        stream: ({ params }) =>
            timer(300).pipe(
                switchMap(() => this.aliensClient.getAliens(
                    params.name,
                    params.cr,
                    params.type,
                    params.environment,
                    params.offset,
                    params.limit))),
    });

    readonly aliens = computed(() => this.resource.value() ?? []);
    readonly loading = this.resource.isLoading;

    setFilters(patch: Partial<AlienFilters>): void {
        this._filters.update(x => ({ ...x, ...patch }));
        this._paging.update(x => ({ ...x, offset: 0 }));
    }

    nextPage(): void {
        this._paging.update(p => ({ ...p, offset: p.offset + p.limit }));
    }
}
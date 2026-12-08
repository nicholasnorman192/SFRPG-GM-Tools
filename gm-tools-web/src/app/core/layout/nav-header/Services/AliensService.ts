import { inject, Service, signal } from "@angular/core";
import { AlienDto, AliensClient } from "../../../../web-api-client";

@Service()
export class AliensService {
    private aliensClient = inject(AliensClient);

    name = signal<string | null>(null);
    cr = signal<string | null>(null);
    type = signal<string | null>(null);
    environment = signal<string | null>(null);
    offset = signal<number>(0);
    limit = signal<number>(25);

    aliens = signal<AlienDto[] | null>(null);

    getAliens(): void {
        this.aliensClient
            .getAliens(this.name(), this.cr(), this.type(), this.environment(), this.offset(), this.limit())
            .subscribe({
                next: (result) => {
                    this.aliens.set(result);
                },
                error: error => console.error(error),
            });
    }
}
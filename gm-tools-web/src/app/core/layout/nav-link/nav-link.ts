import { Component, booleanAttribute, computed, inject, input } from '@angular/core';
import { Router, RouterLink, isActive } from '@angular/router';

@Component({
  imports: [RouterLink],
  // eslint-disable-next-line @angular-eslint/component-selector
  selector: 'li[app-nav-link]',
  host: { class: 'nav-item', '[class.active]': 'isActive()' },
  styleUrl: './nav-link.css',
  templateUrl: './nav-link.html',
})
export class NavLinkComponent {
  private router = inject(Router);

  faIcon = input('');
  routeLink = input(['/']);
  title = input('');
  exact = input(false, { transform: booleanAttribute });

  private activeState = computed(() =>
    isActive(this.router.createUrlTree(this.routeLink()), this.router, {
      paths: this.exact() ? 'exact' : 'subset',
    }),
  );

  protected isActive = computed(() => this.activeState()());
}

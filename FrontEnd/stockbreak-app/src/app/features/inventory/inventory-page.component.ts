import { CommonModule, CurrencyPipe, DatePipe } from '@angular/common';
import { Component, computed, inject, OnDestroy, signal } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { catchError, finalize, of } from 'rxjs';

import { InventoryItem } from '../../core/models/inventory-item.model';
import { OrderResponse } from '../../core/models/order-response.model';
import { InventoryApiService } from '../../data/services/inventory-api.service';
import { OrdersApiService } from '../../data/services/orders-api.service';

@Component({
  selector: 'app-inventory-page',
  standalone: true,
  imports: [CommonModule, FormsModule, CurrencyPipe, DatePipe],
  templateUrl: './inventory-page.component.html',
  styleUrl: './inventory-page.component.css'
})
export class InventoryPageComponent {
  private readonly inventoryApi = inject(InventoryApiService);
  private readonly ordersApi = inject(OrdersApiService);
  private toastTimeoutId: ReturnType<typeof setTimeout> | null = null;

  readonly allItems = signal<InventoryItem[]>([]);
  readonly loading = signal(false);
  readonly loadingLowStock = signal(false);
  readonly submittingOrder = signal(false);
  readonly selectedProductId = signal<number | null>(null);

  readonly query = signal('');
  readonly cantidad = signal<number>(1);

  readonly feedback = signal<{ type: 'success' | 'error'; message: string } | null>(null);
  readonly lastOrder = signal<OrderResponse | null>(null);

  readonly filteredItems = computed(() => {
    const text = this.query().trim().toLowerCase();
    if (!text) {
      return this.allItems();
    }

    return this.allItems().filter((item) => item.nombre.toLowerCase().includes(text));
  });

  ngOnInit(): void {
    this.loadInventory();
  }

  ngOnDestroy(): void {
    if (this.toastTimeoutId) {
      clearTimeout(this.toastTimeoutId);
    }
  }

  loadInventory(resetFeedback = true): void {
    this.loading.set(true);
    if (resetFeedback) {
      this.dismissToast();
    }

    this.inventoryApi.getInventory()
      .pipe(
        finalize(() => this.loading.set(false)),
        catchError(() => {
          this.showToast({
            type: 'error',
            message: 'No se pudo cargar el inventario. Verifica que el backend este levantado.'
          });
          return of([]);
        })
      )
      .subscribe((items) => this.allItems.set(items));
  }

  loadLowStock(): void {
    this.loadingLowStock.set(true);

    this.inventoryApi.getLowStock()
      .pipe(
        finalize(() => this.loadingLowStock.set(false)),
        catchError(() => {
          this.showToast({
            type: 'error',
            message: 'No se pudo cargar el inventario critico.'
          });
          return of([]);
        })
      )
      .subscribe((items) => this.allItems.set(items));
  }

  clearFilter(): void {
    this.query.set('');
  }

  isCritical(item: InventoryItem): boolean {
    return item.stockActual <= item.stockMinimo;
  }

  openReplenish(productId: number): void {
    this.selectedProductId.set(productId);
    this.cantidad.set(1);
  }

  closeReplenish(): void {
    this.selectedProductId.set(null);
    this.cantidad.set(1);
  }

  submitOrder(): void {
    const productoId = this.selectedProductId();

    if (!productoId) {
      this.showToast({ type: 'error', message: 'No hay producto seleccionado.' });
      return;
    }

    if (!Number.isFinite(this.cantidad()) || this.cantidad() <= 0) {
      this.showToast({ type: 'error', message: 'La cantidad debe ser mayor a 0.' });
      return;
    }

    this.submittingOrder.set(true);

    this.ordersApi.createOrder({ productoId, cantidad: this.cantidad() })
      .pipe(
        finalize(() => this.submittingOrder.set(false)),
        catchError((error) => {
          const backendMessage = typeof error?.error === 'string'
            ? error.error
            : 'No se pudo crear la orden de reposicion.';

          this.showToast({ type: 'error', message: backendMessage });
          return of(null);
        })
      )
      .subscribe((order) => {
        if (!order) {
          return;
        }

        this.lastOrder.set(order);
        this.showToast({
          type: 'success',
          message: `Orden #${order.id} creada correctamente para el producto ${order.productoId}.`
        });
        this.closeReplenish();
        this.loadInventory(false);
      });
  }

  dismissToast(): void {
    this.feedback.set(null);

    if (this.toastTimeoutId) {
      clearTimeout(this.toastTimeoutId);
      this.toastTimeoutId = null;
    }
  }

  private showToast(notice: { type: 'success' | 'error'; message: string }): void {
    this.feedback.set(notice);

    if (this.toastTimeoutId) {
      clearTimeout(this.toastTimeoutId);
    }

    this.toastTimeoutId = setTimeout(() => {
      this.feedback.set(null);
      this.toastTimeoutId = null;
    }, 3500);
  }
}

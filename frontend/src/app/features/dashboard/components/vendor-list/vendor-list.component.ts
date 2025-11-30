import { CommonModule } from '@angular/common';
import { Component, EventEmitter, Input, Output } from '@angular/core';
import { MatButtonModule } from '@angular/material/button';
import { MatCardModule } from '@angular/material/card';
import { MatTableModule } from '@angular/material/table';
import { VendorListItemResponse } from '../../../../core/models/vendor.model';

@Component({
  selector: 'app-vendor-list',
  standalone: true,
  imports: [CommonModule, MatButtonModule, MatCardModule, MatTableModule],
  templateUrl: './vendor-list.component.html',
  styleUrls: ['./vendor-list.component.scss']
})
export class VendorListComponent {
  @Input() vendors: VendorListItemResponse[] | null = [];
  @Input() selectedVendorId: number | null = null;
  @Output() selectVendor = new EventEmitter<number>();

  displayedColumns: (keyof VendorListItemResponse | 'actions')[] = [
    'name',
    'financialHealth',
    'slaUptime',
    'majorIncidentsLast12M',
    'actions'
  ];

  onSelectVendor(vendorId: number): void {
    this.selectVendor.emit(vendorId);
  }

  isSelected(vendorId: number): boolean {
    return this.selectedVendorId === vendorId;
  }
}

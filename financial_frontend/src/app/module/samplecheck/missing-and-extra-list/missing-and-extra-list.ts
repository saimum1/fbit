import { Component, Input, OnChanges, SimpleChange, SimpleChanges, Output, EventEmitter } from '@angular/core';
import { Form } from '@angular/forms';
import { FieldsetModule } from 'primeng/fieldset';
import { FormDataModel } from '../missing-and-extra/missing-and-extra';
import { CommonModule } from '@angular/common';
import { ButtonModule } from 'primeng/button';

@Component({
    selector: 'app-missing-and-extra-list',
    imports: [FieldsetModule, CommonModule, ButtonModule],
    templateUrl: './missing-and-extra-list.html',
    styleUrl: './missing-and-extra-list.scss'
})
export class MissingAndExtraList {
    @Input() ReceivedItem: FormDataModel | null = null;
    @Output() TableDataEmit = new EventEmitter<FormDataModel[]>();
    TableData: FormDataModel[] = [];
    ngOnChanges(changes: SimpleChanges): void {
        if (changes['ReceivedItem'] && this.ReceivedItem) {
            this.TableData.push({ ...this.ReceivedItem });
        }
    }
    RemoveItem(index: number) {
        this.TableData.splice(index, 1);
    }
    EmitTableData() {
        this.TableDataEmit.emit(this.TableData);
    }
}

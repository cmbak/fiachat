import {
  Component,
  Input,
  ViewChild,
  ElementRef,
  AfterViewInit,
} from '@angular/core';

@Component({
  selector: 'app-modal',
  imports: [],
  templateUrl: './modal.component.html',
  styleUrl: './modal.component.css',
})
export class ModalComponent implements AfterViewInit {
  @Input({ required: true }) buttonId!: string;
  @Input({ required: true }) showOnViewInit!: boolean;
  @ViewChild('modal') modal!: ElementRef<HTMLDialogElement>;

  ngAfterViewInit(): void {
    if (this.showOnViewInit) {
      this.modal.nativeElement.showModal();
    }
  }

  close(): void {
    this.modal.nativeElement.close();
  }
}

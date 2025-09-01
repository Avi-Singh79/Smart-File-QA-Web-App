import { Component, Input, OnChanges, SimpleChanges, OnDestroy } from '@angular/core';
import { CommonModule } from '@angular/common';

@Component({
  selector: 'app-file-preview',
  standalone: true,
  imports: [CommonModule],
  templateUrl: './file-preview.component.html'
})
export class FilePreviewComponent implements OnChanges, OnDestroy {
  @Input() file: any = null; 
  blobUrl: string | null = null;

  ngOnChanges(changes: SimpleChanges) {
    if (changes['file'] && this.file) {
      if (this.file.storageUrl) {
        this.blobUrl = this.file.storageUrl;
      }
      else if (this.file.blob instanceof Blob) {
        if (this.blobUrl) {
          URL.revokeObjectURL(this.blobUrl); 
        }
        this.blobUrl = URL.createObjectURL(this.file.blob);
      }
    }
  }

  ngOnDestroy() {
    if (this.blobUrl) {
      URL.revokeObjectURL(this.blobUrl);
    }
  }
}

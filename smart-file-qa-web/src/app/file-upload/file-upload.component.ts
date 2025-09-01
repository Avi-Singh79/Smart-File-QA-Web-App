import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { Component } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { FilePreviewComponent } from '../file-preview/file-preview.component';
import { DomSanitizer, SafeResourceUrl } from '@angular/platform-browser';

interface UploadedFile {
  id: string;
  fileName: string;
  contentType: string;
  storageUrl: string;
  email?: string;
}

@Component({
  selector: 'app-file-upload',
  standalone: true,
  imports: [CommonModule, FormsModule, FilePreviewComponent],
  templateUrl: './file-upload.component.html',
  styleUrls: ['./file-upload.component.css']
})
export class FileUploadComponent {
  selectedFile: File | null = null;
  email: string = '';
  prompt: string = '';
  uploadedFile: UploadedFile | null = null;
  answer: string = '';

  exportedFileUrl?: SafeResourceUrl;
  exportedFileName?: string;
  exportedFileType?: string;

  constructor(private http: HttpClient, private sanitizer: DomSanitizer) {}

  onFileSelected(event: any) {
    this.selectedFile = event.target.files?.[0] ?? null;
  }

  uploadFile() {
    if (!this.selectedFile || !this.email) {
      alert('File and Email are required.');
      return;
    }

    const formData = new FormData();
    formData.append('file', this.selectedFile);
    formData.append('email', this.email);

    this.http.post<UploadedFile>('/api/uploads', formData).subscribe({
      next: (res) => {
        this.uploadedFile = res;
        this.prompt = '';
        this.answer = '';
        alert('File uploaded successfully.');
      },
      error: (err) => {
        console.error(err);
        alert('File upload failed.');
      }
    });
  }

  submitPrompt() {
    if (!this.prompt.trim() || !this.uploadedFile?.id) {
      alert('File must be uploaded and prompt required.');
      return;
    }

    this.http.post<any>(`/api/${this.uploadedFile.id}/prompts`, { prompt: this.prompt })
      .subscribe({
        next: (res) => {
          this.answer = res?.answer?.answerText ?? 'No answer';
        },
        error: (err) => {
          console.error(err);
          alert('Prompt submission failed.');
        }
      });
  }

   exportReport() {
    if (!this.uploadedFile?.id) {
      alert('No uploaded file to export.');
      return;
    }

    this.http.post(`/api/${this.uploadedFile.id}/export`, {id :this.uploadedFile.id}, { responseType: 'blob' })
      .subscribe({
        next: (blob) => {
          this.exportedFileName = this.uploadedFile?.fileName || 'report.pdf';
          this.exportedFileType = blob.type;

          const url = URL.createObjectURL(blob);
          this.exportedFileUrl = this.sanitizer.bypassSecurityTrustResourceUrl(url);

          alert('Report generated and sent over Email.');
        },
        error: (err) => {
          console.error(err);
          alert('Export failed.');
        }
      });
  }
}

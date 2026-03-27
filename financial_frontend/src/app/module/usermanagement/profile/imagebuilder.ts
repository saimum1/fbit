// // src/app/utils/file-upload.ts
// import { HttpClient } from '@angular/common/http';
// import { Observable, map } from 'rxjs';
// import { environment } from 'src/environments/environment';

// /**
//  * Upload a file and return the filename (relative path only)
//  */
// export function uploadFile(http: HttpClient, apiUrl: string, file: File): Observable<string> {
//   const formData = new FormData();
//   formData.append('file', file);

//   return http.post<{ fileName: string }>(`${apiUrl}/api/v1/fileupload/upload`, formData)
//              .pipe(map(res => res.fileName)); // returns only the filename
// }

// /**
//  * Build full URL for displaying a file
//  */
// export function buildFileUrl(fileName: string): string {
// var api= environment.productionApiUrl
//   if (!fileName) return '';
//   return `${api}/api/v1/fileupload/download/${fileName}`;
// }








// src/app/utils/imagebuilder.ts
import { HttpClient } from '@angular/common/http';
import { Observable, map } from 'rxjs';
import { environment } from 'src/environments/environment';
import { v4 as uuidv4 } from 'uuid';

/**
 * Upload a file and return the filename (relative path only)
 */
export function uploadFile(http: HttpClient, apiUrl: string, file: File): Observable<string> {
  const formData = new FormData();

  // Attach a unique id to file name
  const uniqueName = `${uuidv4()}-${file.name}`;
  const renamedFile = new File([file], uniqueName, { type: file.type });
  
  formData.append('file', renamedFile);

  return http.post<{ fileName: string }>(`${apiUrl}/api/v1/fileupload/upload`, formData)
             .pipe(map(res => res.fileName)); // returns only the filename
}

/**
 * Build full URL for displaying a file
 */
export function buildFileUrl(fileName: string): string {
  if (!fileName) return '';
  var api= environment.productionApiUrl
  return `${api}/api/v1/fileupload/download/${fileName}`;
}

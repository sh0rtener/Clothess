import { HttpClient, HttpHeaders } from "@angular/common/http";
import { inject, Injectable } from "@angular/core";
import { Observable } from "rxjs";
import { environment } from "../config/environment";

@Injectable({ providedIn: 'root' })
export class ClothesImageService {
    private readonly http = inject(HttpClient);

    private readonly baseUrl = 'http://localhost:7001/files/';

    upload(file: File, fileName: string): Observable<void> {
        const headers = new HttpHeaders({
            'Content-Type': file.type,
            'Authorization': `Basic ${btoa(`${environment.imageApiUsername}:${environment.imageApiPassword}`)}`
        });

        return this.http.put<void>(
            `${this.baseUrl}/${fileName}`,
            file,
            { headers }
        );
    }
}
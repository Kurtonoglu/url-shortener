import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from '../../environments/environment';

export interface Link {
  id: number;
  slug: string;
  targetUrl: string;
  createdAt: string;
}

// DTO koji šaljemo na POST
export interface CreateLinkDto {
  customSlug?: string;       // opcionalno -> backend može generisati
  targetUrl: string;
}

@Injectable({ providedIn: 'root' })
export class LinkService {
  private apiUrl = `${environment.apiBaseUrl}/Links`;

  constructor(private http: HttpClient) {}

  getLinks(): Observable<Link[]> {
    return this.http.get<Link[]>(this.apiUrl);
  }

  createLink(newLink: CreateLinkDto): Observable<Link> {
    return this.http.post<Link>(this.apiUrl, newLink);
  }

  // Ako baš želiš pingovati redirect endpoint iz UI (nije nužno)
  getBySlug(slug: string): Observable<string> {
  return this.http.get(`${this.apiUrl}/${slug}`, { responseType: 'text' });
}

deleteLink(id: number): Observable<void> {
  return this.http.delete<void>(`${this.apiUrl}/${id}`);
}

updateSlug(id: number, slug: string): Observable<Link> {
  return this.http.put<Link>(`${this.apiUrl}/${id}/slug`, { slug });
}


}

import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { LinkService, Link, CreateLinkDto } from '../../services/link';
import { environment } from '../../../environments/environment';

@Component({
  selector: 'app-link-list',
  standalone: true,
  imports: [CommonModule, FormsModule],
  templateUrl: './link-list.html',
  styleUrls: ['./link-list.css']
})
export class LinkListComponent implements OnInit {
  links: Link[] = [];
  loading = true;
  error = '';

  newLink: { slug?: string; targetUrl: string } = { slug: '', targetUrl: '' };
  creating = false;

  // za edit mode
  editMode: { [key: number]: boolean } = {};
  editedSlug: { [key: number]: string } = {};

  constructor(private linkSvc: LinkService) {}

  ngOnInit(): void {
    this.linkSvc.getLinks().subscribe({
      next: data => { this.links = data; this.loading = false; },
      error: err => { this.error = 'Failed to load links'; this.loading = false; console.error(err); }
    });
  }

  shortUrl(slug: string) {
    return `http://localhost:5057/l/${slug}`;
  }

  addLink() {
    if (!this.newLink.targetUrl?.trim()) return;

    this.creating = true;

    const dto: CreateLinkDto = {
      targetUrl: this.newLink.targetUrl.trim(),
      customSlug: this.newLink.slug?.trim() || undefined
    };

    this.linkSvc.createLink(dto).subscribe({
      next: created => {
        this.links = [created, ...this.links];
        this.newLink = { slug: '', targetUrl: '' };
        this.creating = false;
      },
      error: err => {
        this.error = 'Kreiranje nije uspjelo (slug možda zauzet ili URL nevažeći).';
        this.creating = false;
        console.error(err);
      }
    });
  }

  deleteLink(id: number) {
    this.linkSvc.deleteLink(id).subscribe({
      next: () => {
        this.links = this.links.filter(l => l.id !== id);
      },
      error: err => {
        this.error = 'Brisanje nije uspjelo.';
        console.error(err);
      }
    });
  }

  // === EDIT ===
  startEdit(link: Link) {
    this.editMode[link.id] = true;
    this.editedSlug[link.id] = link.slug; // inicijalna vrijednost
  }

  cancelEdit(link: Link) {
  this.editMode[link.id] = false;
  this.editedSlug[link.id] = link.slug; // reset na original
}

  saveEdit(link: Link) {
    const newSlug = this.editedSlug[link.id]?.trim();
    if (!newSlug || newSlug === link.slug) {
      this.cancelEdit(link);
      return;
    }

    this.linkSvc.updateSlug(link.id, newSlug).subscribe({
      next: () => {
        link.slug = newSlug; // lokalno ažuriraj
        this.editMode[link.id] = false;
      },
      error: err => {
        this.error = 'Edit nije uspio.';
        console.error(err);
      }
    });
  }
}

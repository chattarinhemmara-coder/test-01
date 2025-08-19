import { Component, effect, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { HttpClient } from '@angular/common/http';

type Person = {
  id: number;
  firstName: string;
  lastName: string;
  birthDate: string; // YYYY-MM-DD
  address: string;
};

@Component({
  selector: 'app-root',
  standalone: true,
  imports: [CommonModule, FormsModule],
  templateUrl: './app.component.html',
  styleUrls: ['./app.component.css']
})
export class AppComponent {
  title = 'FullStack Test – Angular';
  apiBase = 'http://localhost:5146'; // adjust if backend port differs
  people = signal<Person[]>([]);
  search = signal<string>('');

  // Add modal fields
  firstName = '';
  lastName = '';
  birthDate = '';
  address = '';
  age = '';

  constructor(private http: HttpClient) {
    this.load();
  }

  load() {
    this.http.get<Person[]>(`${this.apiBase}/api/people`).subscribe(r => this.people.set(r));
  }

  get filtered() {
    const q = (this.search() || '').toLowerCase();
    return this.people().filter(p => (`${p.firstName} ${p.lastName}`).toLowerCase().includes(q));
  }

  onBirthChange() {
    if (!this.birthDate) { this.age = ''; return; }
    const y = Number(this.birthDate.split('-')[0]);
    const cy = new Date().getFullYear();
    this.age = isNaN(y) ? '' : String(cy - y);
  }

  async save() {
    if (!this.firstName.trim() || !this.lastName.trim() || !this.birthDate || !this.address.trim()) {
      alert('กรอกข้อมูลให้ครบถ้วน'); return;
    }
    const payload = {
      firstName: this.firstName.trim(),
      lastName: this.lastName.trim(),
      birthDate: this.birthDate,
      address: this.address.trim()
    };
    try {
      await this.http.post(`${this.apiBase}/api/people`, payload).toPromise();
      // append by reloading list (keeps order with new row at bottom)
      this.load();
      // close modal
      (document.getElementById('addModalClose') as HTMLButtonElement)?.click();
    } catch (e:any) {
      alert(e?.message || 'บันทึกไม่สำเร็จ');
    }
  }

  // View modal binding
  viewPerson: Person | null = null;
  openView(p: Person) {
    this.viewPerson = p;
    // compute age
    const y = Number(p.birthDate.split('-')[0]);
    const cy = new Date().getFullYear();
    (document.getElementById('viewAge') as HTMLInputElement).value = isNaN(y) ? '' : String(cy - y);
  }

  resetAddForm() {
    this.firstName = '';
    this.lastName = '';
    this.birthDate = '';
    this.address = '';
    this.age = '';
  }
}

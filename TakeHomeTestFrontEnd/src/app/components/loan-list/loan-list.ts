import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { LoanService } from '../../services/loan';
import { Loan } from '../../models/loan.model';
import { FormsModule } from '@angular/forms';

@Component({
  selector: 'app-loan-list',
  imports: [CommonModule, FormsModule], 
  standalone: true,
  templateUrl: './loan-list.html',
  styleUrls: ['./loan-list.css']
})
export class LoanListComponent implements OnInit {

  loans: Loan[] = [];
  pagedLoans: Loan[] = []; // ← solo los loans de la página actual
  loading = true;
  selectedLoan: Loan | null = null; 
  isNewLoan = false;

  // Paginación
  currentPage = 1;
  pageSize = 5;
  totalPages = 0;

  constructor(private loanService: LoanService) { }

  ngOnInit(): void {
    this.loadLoans();
  }

  loadLoans() {
    this.loading = true;
    this.loanService.getLoans().subscribe({
      next: data => {
        this.loans = data;
        this.totalPages = Math.ceil(this.loans.length / this.pageSize);
        this.setPage(this.currentPage);
        this.loading = false;
      },
      error: err => {
        console.error('Error fetching loans', err);
        this.loading = false;
      }
    });
  }

  setPage(page: number) {
    if (page < 1) page = 1;
    if (page > this.totalPages) page = this.totalPages;

    this.currentPage = page;

    const startIndex = (page - 1) * this.pageSize;
    const endIndex = startIndex + this.pageSize;
    this.pagedLoans = this.loans.slice(startIndex, endIndex);
  }

  nextPage() {
    if (this.currentPage < this.totalPages) {
      this.setPage(this.currentPage + 1);
    }
  }

  prevPage() {
    if (this.currentPage > 1) {
      this.setPage(this.currentPage - 1);
    }
  }

  editLoan(loan: Loan) {
    this.selectedLoan = { ...loan }; 
    if (this.selectedLoan.status === 'Active') this.selectedLoan.status = "0";
    else if (this.selectedLoan.status === 'Paid') this.selectedLoan.status = "1";

    this.isNewLoan = false;
  }

  createNewLoan() {
    this.selectedLoan = {
      id: 0,
      applicantName: '',
      amount: 0,
      currentBalance: 0,
      status: 'Active'
    } as Loan; 
    this.isNewLoan = true;
  }
  
  saveLoan() {
    if (!this.selectedLoan) return;

    if (this.isNewLoan) {
      this.loanService.createLoan(this.selectedLoan).subscribe({
        next: created => {
          this.selectedLoan = null;
          this.isNewLoan = false;
          this.loadLoans(); 
        },
        error: err => console.error('Error creating loan', err)
      });
    } else {
      this.loanService.updateLoan(this.selectedLoan).subscribe({
        next: updated => {
          this.selectedLoan = null;
          this.loadLoans();
        },
        error: err => console.error('Error updating loan', err)
      });
    }
  }

  deleteLoan(id: number) {
    if (!confirm('Are you sure you want to delete this loan?')) return;

    this.loanService.deleteLoan(id).subscribe({
      next: () => {
        this.loans = this.loans.filter(l => l.id !== id);
        this.totalPages = Math.ceil(this.loans.length / this.pageSize);
        if (this.currentPage > this.totalPages) this.currentPage = this.totalPages;
        this.setPage(this.currentPage);
      },
      error: err => console.error('Error deleting loan', err)
    });
  }

  cancelEdit() {
    this.selectedLoan = null;
    this.isNewLoan = false;
  }
}

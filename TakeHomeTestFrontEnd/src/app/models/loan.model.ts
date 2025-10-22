export interface Loan {
  id: number;
  amount?: number;
  currentBalance?: number;
  status: string;
  applicantId: number;
  applicantName: string;
  payment: number;
}

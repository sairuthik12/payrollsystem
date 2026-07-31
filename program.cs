// Practical 2: Employee Payroll System
// Demonstrating Inheritance, Interface and Polymorphism

// Interface
interface Payroll {
    double calculateSalary();
    void displaySalary();
}

// Parent class
class Employee {
    protected int id;
    protected String name;
    protected double basicSalary;

    Employee(int id, String name, double basicSalary) {
        this.id = id;
        this.name = name;
        this.basicSalary = basicSalary;
    }

    void displayEmployee() {
        System.out.println("Employee ID   : " + id);
        System.out.println("Employee Name : " + name);
        System.out.println("Basic Salary  : " + basicSalary);
    }
}

// Child class 1
class PermanentEmployee extends Employee implements Payroll {

    PermanentEmployee(int id, String name, double basicSalary) {
        super(id, name, basicSalary);
    }

    @Override
    public double calculateSalary() {
        double hra = basicSalary * 0.20;
        double da = basicSalary * 0.10;
        double pf = basicSalary * 0.12;

        return basicSalary + hra + da - pf;
    }

    @Override
    public void displaySalary() {
        displayEmployee();
        System.out.println("Net Salary    : " + calculateSalary());
    }
}

// Child class 2
class ContractEmployee extends Employee implements Payroll {

    ContractEmployee(int id, String name, double basicSalary) {
        super(id, name, basicSalary);
    }

    @Override
    public double calculateSalary() {
        double allowance = basicSalary * 0.10;
        return basicSalary + allowance;
    }

    @Override
    public void displaySalary() {
        displayEmployee();
        System.out.println("Net Salary    : " + calculateSalary());
    }
}

// Main class
public class EmployeePayrollSystem {

    public static void main(String[] args) {

        // Polymorphism: parent/interface reference
        Payroll employee1 = new PermanentEmployee(
                101, "Pavan", 30000
        );

        Payroll employee2 = new ContractEmployee(
                102, "Rahul", 25000
        );

        System.out.println("===== PERMANENT EMPLOYEE =====");
        employee1.displaySalary();

        System.out.println();

        System.out.println("===== CONTRACT EMPLOYEE =====");
        employee2.displaySalary();
    }
}

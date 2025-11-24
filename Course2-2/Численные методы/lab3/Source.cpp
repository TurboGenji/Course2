#include <iostream>
using namespace std;

double X1(double x2, double x3, double x4) {
	return -1.21 + 0.14 * x2 - 0.19 * x3 - 0.08 * x4;
}

double X2(double x1, double x3, double x4) {
	return -1.69 - 0.1 * x1 - 0.13 * x3 -0.22 * x4;
}

double X3(double x1, double x2, double x4) {
	return -1.63 - 0.21 * x1 - 0.15 * x2 - 0.13 * x4;
}

double X4(double x1, double x2, double x3) {
	return -2.39 - 0.07 * x1 - 0.2 * x2 - 0.81 * x3;
}

double WholeEq(double A[], double x[]) {
	double res = 0;
	for (int i = 0; i < 4; i++)
		res += A[i] * x[i];
	return res;
}

void main() {
	setlocale(LC_ALL, "ru");
	double X[] = {-1, -1, -1, -2};
	double b[] = {-13.2, -37.8, 16, -28.9};
	double A[][4] = {
		{10.9, -1.6, 2.1, 0.9},
		{2.4, 22.4, 3, 5},
		{-2.1, -1.5, -9.8, -1.3},
		{0.9, 2.5, 1.3, 12.1}
	};
	for (int i = 1; ; i++) {
		double E[] = {0,0,0,0};
		cout << "Иттерация: " << i << endl;
		double Xt[] = { 0,0,0,0 };
		Xt[0] = X1(X[1], X[2], X[3]);
		Xt[1] = X2(Xt[0], X[2], X[3]);
		Xt[2] = X3(Xt[0], Xt[1], X[3]);
		Xt[3] = X4(Xt[0], Xt[1], Xt[2]);
		for (int d = 1; d <= 4; d++) {
			cout << "x" << d << " = " << Xt[d - 1] << endl;
		}
		cout << "------" << endl;
		cout << "Невязка #" << i << ":\n";
		for (int d = 0; d < 4; d++) {
			cout << "E = " << b[d] - WholeEq(A[d], Xt) << endl;
			X[d] = Xt[d];
		}
		
		system("PAUSE");
	}
}
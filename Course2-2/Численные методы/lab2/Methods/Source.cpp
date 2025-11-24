#include <iostream>
#include <conio.h>

//x^3 + 0.4x - 1.2 = 0
//[0;1]

#define stopWord 0.01

bool isNeg(double x) {
	return x < 0;
}

double F(double x) {
	return pow(x, 3) + 0.4 * x - 1.2;
}

double Fr(double x) {
	return pow(x, 2) * 3 + 0.4;
}

double MethodDividing(double a, double b) {
	std::cout << "\tMethod of Dividing\n";
	int itteration = 1;
	while (abs(a - b) > stopWord) {
		std::cout << '[' << a << ", " << b << ']' << std::endl;
		double x = (a + b) / 2;
		std::cout << "x = " << x << std::endl << std::endl;
		bool Asign = isNeg(F(a));
		bool Bsign = isNeg(F(b));
		bool Xsign = isNeg(F(x));
		itteration++;
		if (Asign xor Xsign) {
			b = x;
			continue;
		}
		if (Bsign xor Xsign) {
			a = x;
			continue;
		}
		throw "Somehow you screwed it. No different signs";
	}
	double x = (a + b) / 2;
	std::cout << "Result: " << x << " within " << itteration << " itterations" << std::endl;
	std::cout << "Accuracy: " << abs(0.94 - x) / x * 100 << std::endl << std::endl;
}

double m(double x1, double x2) {
	if (Fr(x1) > Fr(x2)) return Fr(x2);
	return Fr(x1);
}

double MethodNyutona(double x) {
	std::cout << "\tMethod Nyutona\n";
	double x1 = x - F(x) / Fr(x);
	int itteration = 1;
	while (abs(x1 - x) > stopWord) {
		std::cout << "Itteration " << itteration++ << ": " << x1 << std::endl;
		std::cout << "Difference: " << abs(x1 - x) << std::endl << std::endl;
		x = x1;
		x1 = x - F(x) / Fr(x);
	}
	std::cout << "Result: " << x1 << " within " << itteration << " itterations" << std::endl;
	if (abs(0.94 - x1) > (abs(F(x)) / m(0.0, 1.0))) throw "Doesn't follow rules [Nyuton]";
	std::cout << abs(0.94 - x1) << " <= " << (abs(F(x)) / m(0.0, 1.0)) << std::endl;
	std::cout << "Accuracy: " << abs(0.94 - x1) / 0.94 * 100 << std::endl << std::endl;
	return x1;
}

double Fi(double x) {
	return pow((1.2 - 0.4 * x), 1/3.0);
}
double FiR(double x) {
	return -0.4/ (3 * 2 *pow(pow(1.2 - 0.4 * x, 1/3.0), 2));
}
double MethodItterations(double x) {
	std::cout << "\tMethod of simple itterations\n";
	double x1 = Fi(x);
	int itteration = 1;
	while (abs(x1 - x) > stopWord) {
		std::cout << "Itteration " << itteration++ << ": " << x1 << std::endl;
		std::cout << "Difference: " << abs(x1 - x) << std::endl << std::endl;
		x = x1;
		x1 = Fi(x);
		if (abs(FiR(x)) > 1 || abs(FiR(x)) < 0) 
			throw "Change constant. The value of FiR left boundaries.";
	}
	std::cout << "Result: " << x1 << " within " << itteration << " itterations\n";
	double M = 0.6;
	if (abs(x1 - 0.94) > ((M / (1 - M)) * abs(x1 - x))) throw "Doesn't follow rules [Divide]";
	std::cout << abs(x1 - 0.94) << " <= " << (M / (1 - M)) * abs(x1 - x) << std::endl;
	std::cout << "Accuracy: " << abs(x1 - 0.94) / 0.94 * 100;
	return x1;
}

void main() {
	double x = 1;
	try {
		MethodDividing(0.0, 1.0);
		MethodNyutona(x);
		MethodItterations(x);
	}
	catch (const char* e) {
		std::cout << e;
	}
}
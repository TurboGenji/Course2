#include <iostream>
#include <string>
#include <iomanip>
#include <Windows.h>

struct object {
	std::string name;
	int weight;
	int price;
};

bool* backpack(object* s, int len, int capacity) {
	int** table = new int*[len + 1];
	for (int i = 0; i < len + 1; i++) {
		table[i] = new int[capacity + 1];
	}
	for (int i = 0; i < len + 1; i++)
		for (int d = 0; d < capacity + 1; d++) 
			table[i][d] = 0;
	for (int i = 1; i < len + 1; i++) {
		for (int d = 0; d < capacity + 1; d++) {
			if (d >= s[i - 1].weight) table[i][d] += s[i - 1].price + table[i-1][d - s[i-1].weight];
			if (table[i][d] < table[i - 1][d]) 
				table[i][d] = table[i - 1][d];
		}
	}
	for (int i = 0; i < len + 1; i++) {
		for (int d = 0; d < capacity + 1; d++)
			std::cout << std::setw(5) << table[i][d] << ' ';
		std::cout << std::endl;
	}
	bool* res = new bool[len];
	for (int i = 0; i < len; i++) res[i] = 0;
	int d = capacity;
	for (int i = len; i > 0; i--)
		if (table[i][d] != table[i - 1][d]) {
			d -= s[i - 1].weight;
			res[i - 1] = 1;
		}
	return res;
}

void main() {
	setlocale(LC_ALL, "ru"); SetConsoleCP(1251); SetConsoleOutputCP(1251);
	std::cout << "Введите размер рюкзака: ";
	int i;
	std::cin >> i;
	int k;
	std::cout << "Введите количество предметов: ";
	std::cin >> k;
	object* s = new object[k];
	std::cout << "Введите предметы:\n";
	for (int d = 0; d < k; d++) {
		std::cout << "Имя: ";
		std::cin >> s[d].name;
		std::cout << "Вес: ";
		std::cin >> s[d].weight;
		std::cout << "Цена: ";
		std::cin >> s[d].price;
	}
	bool* res = backpack(s, k, i);
	std::cout << "\nРезультат\n";
	for (int i = 0; i < k; i++) {
		if (res[i]) {
			std::cout << s[i].name << ' ';
		}
	}
}
#include <iostream>
#include <iomanip>
#include <vector>
#include "Boat.h"
using namespace std;

void BoolIncrease(vector<bool>& bools) {
	int index = 0;
	while(true){
		if (index == bools.size()) return;
		if (bools[index]) {
			bools[index] = !bools[index];
			index++;
			continue;
		}
		else {
			bools[index] = !bools[index];
			return;
		}
	};
}
bool Reseted(vector<bool> bools) {
	bool reset = true;
	for (int i = 0; i < bools.size() && reset; i++)
		reset = reset && !bools[i];
	return reset;
}

vector<vector<int>> Combinations(vector<int> array, int LenOfVar) {
	vector<vector<int>> temp;
	vector<bool> check(array.size(), false);
	do {
		vector<int> example;
		for (int i = 0; i < array.size(); i++)
			if (check[i]) example.push_back(array[i]);
		if (example.size() == LenOfVar) temp.push_back(example);
		BoolIncrease(check);
	} while (!Reseted(check));
	return temp;
}

vector<vector<int>> Variety(vector<int> array) {
	vector<vector<int>> temp;
	vector<bool> check(array.size(), false);
	do {
		vector<int> example;
		for (int i = 0; i < array.size(); i++)
			if (check[i]) example.push_back(array[i]);
		temp.push_back(example);
		BoolIncrease(check);
	} while (!Reseted(check));
	return temp;
}

void showResult(vector<vector<int>> res) {
	for (int i = 0; i < res.size(); i++) {
		cout << setw(3) << i << ": { ";
		if (res[i].size() == 0)
		{
			cout << "Пустое множество }\n";
			continue;
		}
		for (int j = 0; j < res[i].size(); j++)
			cout << res[i][j] << ' ';
		cout << '}' << endl;
	}
	cout << "Всего: " << res.size() << endl << endl;
}

vector<vector<int>> Rearrangement(vector<int> array) {
	vector<vector<int>> temp;
	if (array.size() == 1) {
		temp.push_back(array);
		return temp;
	}
	for (int i = 0; i < array.size(); i++) {
		vector<int> example;
		example.push_back(array[i]);
		vector<int> giveaway;
		for (int j = 0; j < array.size(); j++)
			while (giveaway.size() < array.size() - 1) {
				if (j != i) giveaway.push_back(array[j++]);
				else j++;
			}
		vector<vector<int>> res = Rearrangement(giveaway);
		for (int results = 0; results < res.size(); results++) {
			vector<int> result;
			result.push_back(example.back());
			for (int inside = 0; inside < res[results].size(); inside++)
				result.push_back(res[results][inside]);
			temp.push_back(result);
		}
	}
	return temp;
}

vector<vector<int>> Placement(vector<int> array, int size) {
	vector<vector<int>> temp = Combinations(array, size);
	vector<vector<int>> result;
	for (int i = 0; i < temp.size(); i++) {
		vector<vector<int>> results = Rearrangement(temp[i]);
		for (int j = 0; j < results.size(); j++)
			result.push_back(results[j]);
	}
	return result;
}

int main() {
	setlocale(LC_ALL, "ru");
	vector<vector<int>> result1 = Variety(vector<int>{1, 2, 3, 4});
	cout << "Задание 1\n";
	showResult(result1);
	vector<vector<int>> result2 = Combinations(vector<int>{1, 2, 3, 4, 5, 6}, 3);
	cout << "Задание 2\n";
	showResult(result2);
	cout << "Задание 3\n";
	vector<vector<int>> result3 = Rearrangement(vector<int>{1, 2, 3});
	showResult(result3);
	vector<vector<int>> result4 = Placement(vector<int>{1, 2, 3, 4}, 3);
	cout << "Задание 4\n";
	showResult(result4);

#define NN (sizeof(v)/sizeof(int))
#define MM 5
#define NumberOfCrates 35

	
	int v[NumberOfCrates]; // вес
	int c[NumberOfCrates]; // доход 
	int minv[NumberOfCrates];    // минимальный  вес 
	int maxv[NumberOfCrates];    // максимальный вес
	short r[MM];
	time_t t1 = clock();
	for (int i = 0; i < NumberOfCrates; i++) {
		v[i] = rand() % 100 + 100;
		c[i] = rand() % 100;
		minv[i] = rand() % 70 + 50;
		maxv[i] = rand() % 700 + 150;
	}
	int cc = boat_с(
		MM,    // [in]  количество мест для контейнеров
		minv,  // [in]  максимальный вес контейнера на каждом  месте 
		maxv,  // [in]  минимальный вес контейнера на каждом  месте  
		NN,    // [in]  всего контейнеров  
		v,     // [in]  вес каждого контейнера  
		c,     // [in]  доход от перевозки каждого контейнера   
		r      // [out] номера  выбранных контейнеров  
	);
	time_t t2 = clock();
	time_t res = t2 - t1;
	cout << res << endl;
	std::cout << std::endl << "- Задача о размещении контейнеров на судне -";
	std::cout << std::endl << "- общее количество контейнеров   : " << NN;
	std::cout << std::endl << "- количество мест для контейнеров  : " << MM;
	std::cout << std::endl << "- минимальный  вес контейнера  : ";
	for (int i = 0; i < MM; i++) std::cout << std::setw(3) << minv[i] << " ";
	std::cout << std::endl << "- максимальный вес контейнера  : ";
	for (int i = 0; i < MM; i++) std::cout << std::setw(3) << maxv[i] << " ";
	std::cout << std::endl << "- вес контейнеров      : ";
	for (int i = 0; i < NN; i++) std::cout << std::setw(3) << v[i] << " ";
	std::cout << std::endl << "- доход от перевозки     : ";
	for (int i = 0; i < NN; i++) std::cout << std::setw(3) << c[i] << " ";
	std::cout << std::endl << "- выбраны контейнеры (0,1,...,m-1) : ";
	for (int i = 0; i < MM; i++) std::cout << r[i] << " ";
	std::cout << std::endl << "- доход от перевозки     : " << cc;
	std::cout << std::endl << std::endl;

}
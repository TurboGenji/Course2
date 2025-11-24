#include <iostream>
#include <Windows.h>
#include <vector>
#include <cmath>
#include <iomanip>
#include <random>
#include <string>

using namespace std;
#define INF 2147483647
vector<vector<int>> matrix;
int n = 8;
int nachpopulation;
int kolScreshch;
double percentMutation;
int kolEvolution;

class Chromosome {
public:
	vector<int> curpath;
	double lengthOfpath;

	Chromosome(int n) {
		for (int i = 0; i < n; i++) {
			curpath.push_back(i);
		}
		random_shuffle(curpath.begin(), curpath.end());
		lengthOfpath = calculateLengthOfPath();
	}

	double calculateLengthOfPath() {
		double curdist = 0;
		for (int i = 0; i < curpath.size(); i++) {
			curdist += matrix[curpath[i]][curpath[(i + 1) % curpath.size()]];
		}
		return curdist;
	}

	static vector<Chromosome> crossover(const Chromosome& first_parent, const Chromosome& second_parent) {
		int size = first_parent.curpath.size();
		vector<Chromosome> child;
		Chromosome children1(size);
		Chromosome children2(size);

		children1.curpath.assign(size, -1);
		children2.curpath.assign(size, -1);

		int crossoverStart = 0;
		int crossoverEnd = rand() % size;
		for (int i = crossoverStart; i <= crossoverEnd; i++) {
			children1.curpath[i] = first_parent.curpath[i];
		}

		int buf = crossoverEnd + 1;
		for (int i = 0; i < size; i++) {
			if (find(children1.curpath.begin(), children1.curpath.end(), second_parent.curpath[i]) == children1.curpath.end()) {
				if (buf < size) {
					children1.curpath[buf] = second_parent.curpath[i];
					buf++;
				}
			}
		}
		children1.lengthOfpath = children1.calculateLengthOfPath();

		for (int i = crossoverStart; i <= crossoverEnd; i++) {
			children2.curpath[i] = second_parent.curpath[i];
		}

		buf = crossoverEnd + 1;
		for (int i = 0; i < size; i++) {
			if (find(children2.curpath.begin(), children2.curpath.end(), first_parent.curpath[i]) == children2.curpath.end()) {
				if (buf < size) {
					children2.curpath[buf] = first_parent.curpath[i];
					buf++;
				}
			}
		}
		children2.lengthOfpath = children2.calculateLengthOfPath();

		child.push_back(children1);
		child.push_back(children2);
		return child;
	}

	void mutate() {
		for (int i = 0; i < curpath.size(); i++) {
			if ((rand() / (double)RAND_MAX) < percentMutation) {
				int j = rand() % curpath.size();
				swap(curpath[i], curpath[j]);
			}
		}
		lengthOfpath = calculateLengthOfPath();
	}
};


Chromosome parentSelection(const vector<Chromosome>& population) {
	int parentssize = 10;
	vector<Chromosome> parents;
	for (int i = 0; i < parentssize; i++) {
		parents.push_back(population[rand() % population.size()]);
	}
	return *min_element(parents.begin(), parents.end(), [](const Chromosome& a, const Chromosome& b) {
		return a.lengthOfpath < b.lengthOfpath;
		});
}


void geneticAlgorithm() {
	vector<Chromosome> population;
	for (int i = 0; i < nachpopulation; i++) {
		population.emplace_back(n);
	}
	for (int generation = 0; generation < kolEvolution; generation++) {
		for (int i = 0; i < kolScreshch; i++) {
			Chromosome parent1 = parentSelection(population);
			Chromosome parent2 = parentSelection(population);

			vector<Chromosome> offspring = Chromosome::crossover(parent1, parent2);
			offspring[0].mutate();
			offspring[1].mutate();
			population.push_back(offspring[0]);
			population.push_back(offspring[1]);
		}
		sort(population.begin(), population.end(), [](const Chromosome& a, const Chromosome& b) {
			return a.lengthOfpath < b.lengthOfpath;
			});
		cout << "\n\nЌомер поколени€: " << generation + 1 << '\n';
		Chromosome best = *min_element(population.begin(), population.end(), [](const Chromosome& a, const Chromosome& b) {
			return a.lengthOfpath < b.lengthOfpath;
			});
		cout << "ћинимальный путь\n";
		for (int i = 0; i < best.curpath.size(); i++) {
			cout << best.curpath[i]+1 << ' ';
		}
		cout << '\n';
		cout << "ƒлина пути = " << best.lengthOfpath << '\n';
		cout << "попул€ци€:\n";
		for (int i = 0; i < population.size(); i++)
		{
			if (i == population.size()/2)
			{
				cout << "---- ниже линии в отбор не вход€т\n";
			}
			for (int j = 0; j < population[i].curpath.size(); j++)
			{
				cout << population[i].curpath[j]+1<<' ';
			}
			cout << " длина: " << population[i].lengthOfpath<<'\n';
		}
		vector<Chromosome> newpopulation;
		for (int i = 0; i < population.size() / 2; i++) {
			newpopulation.push_back(population[i]);
		}
		population = newpopulation;

	}
}

void print(vector<vector<int>> matrix) {
	for (int i = 0; i < matrix.size(); i++)
	{
		cout << i + 1 << ": ";
		for (int j = 0; j < matrix[i].size(); j++)
		{
			if (matrix[i][j] != INT_MAX)
			{
				cout << setw(2)<<matrix[i][j]<<' ';
			}
			else
			{
				cout <<"-  ";
			}
		}
		cout << '\n';
	}
}
bool isNumber(string& str)
{
	for (char const& c : str) {
		if (!std::isdigit(c)) return false;
	}
	return true;
}
int main() {
	SetConsoleCP(1251);
	SetConsoleOutputCP(1251);
	matrix = { { INT_MAX, 25, 40, 30, 27, 10, 5,   9},
				{ 10, INT_MAX,17, 30, 25, 15, 20,  10},
				{ 15, 7,  INT_MAX,6,  1,  20, 30,  25},
				{ 31, 21, 8, INT_MAX, 6,  10, 5,   9 },
				{ 24, 14, 9,  8, INT_MAX, 15, 20,  10 },
				{ 9,  18, 19, 11, 20, INT_MAX,17,  30 },
				{ 6,  24, 28, 4,  19, 30, INT_MAX, 6 },
				{ 10, 20, 27, 5,  15, 17, 5, INT_MAX } };
	cout << "¬ведите начальный размер попул€ции\n";
	cin >> nachpopulation;
	int buf = nachpopulation * 100;
	cout << "¬ведите количество скрещиваний, которое будет выполн€тьс€ на каждом цикле\n";
	cin >> kolScreshch;
	cout << "¬ведите показатель мутации(<= 1)\n";
	cin >> percentMutation;
	cout << "¬ведите количество циклов эволюции\n";
	cin >> kolEvolution;
	char c = 'y';
	cout << "¬водить новый город? y/n:";
	cin >> c;
	while (c != 'n')
	{
		if (c == 'y') {
			vector<int> v(n);
			for (int i = 0; i < n; i++)
			{
				cout << "¬ведите рассто€ние из " << n+1 << "-го в " << i + 1 << "-й город ('-' если нет ребра): ";
				string d;
				cin >> d;
				if (isNumber(d))
					v[i] = stoi(d);
				else if (d.compare("-") != 0)
					v[i] = 1;
				else
					v[i] = INT_MAX;
				cout << "¬ведите рассто€ние из " << i + 1 << "-го в " << n+1 << "-й город ('-' если нет ребра): ";
				cin >> d;
				if (isNumber(d))
					matrix[i].push_back(stoi(d));
				else if (d.compare("-") != 0)
					v[i] = 1;
				else matrix[i].push_back(INT_MAX);
			}
			n++;
			v.push_back(INT_MAX);
			matrix.push_back(v);
			print(matrix);
		}
		else
			cout << "некорректный ввод\n";
		cout << "¬водить новый город? y/n:";
		cin >> c;
	}
	cout << "удалить город? y/n:";
	cin >> c;
	while (c != 'n')
	{
		if (c == 'y') {
			cout << "введите номер города: ";
			int idx; cin >> idx;
			matrix.erase(matrix.begin() + idx - 1);
			for (int i = 0; i < matrix.size(); i++)
			{
				matrix[i].erase(matrix[i].begin() + idx-1);
			}
			n--;
			print(matrix);
		}
		else
			cout << "некорректный ввод\n";
		cout << "удалить ещЄ один город? y/n:";
		cin >> c;
	}
	cout << "изменить ребро? y/n:";
	cin >> c;
	while (c != 'n')
	{
		if (c == 'y') {
			cout << "введите номер города, из которого выходит ребро: ";
			int first; cin >> first;
			cout << "введите номер города, в который входит ребро: ";
			int second; cin >> second;
			cout << "введите значение рассто€ни€ путиё или '-', дл€ удалени€ пути";
			string d;
			cin >> d;
			if (isNumber(d))
				matrix[first-1][second-1] = stoi(d);
			else if (d.compare("-") == 0)
				matrix[first - 1][second - 1] = INT_MAX;
			print(matrix);
		}
		else
			cout << "некорректный ввод\n";
		cout << "удалить ещЄ одно ребро? y/n:";
		cin >> c;
	}
	geneticAlgorithm();
}
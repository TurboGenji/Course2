#include <iostream>
#include <vector>
#include <ctime>
#include <random>

using namespace std;

void randBox(vector<int>& boxes) {
	for (int i = 0; i < boxes.size(); i++)
		boxes[i] = i;
	random_shuffle(boxes.begin(), boxes.end());
}

int randPrisoner(int N) {
	vector<int>boxes(100);
	int succes = 0;
	for (int experiments = 0; experiments < N; experiments++)
	{
		randBox(boxes);
		int found = 0;
		for (int prisoner = 0; prisoner < boxes.size(); prisoner++)
		{
			vector<bool> visited(boxes.size(), false);
			for (int box = 0; box < 50;)
			{
				int rnd = rand() % boxes.size();
				if (!visited[rnd])
				{
					box++;
					visited[rnd] = true;
					if (boxes[rnd] == prisoner)
					{
						found++;
						break;
					}
				}
			}
		}
		if (found == 100)
		{
			succes++;
		}
	}
	return succes;
}

int algPrisoners(int N) {
	int succes = 0;
	vector<int>boxes(100);
	for (int experiments = 0; experiments < N; experiments++)
	{
		randBox(boxes);
		int found = 0;
		for (int prisoner = 0; prisoner < boxes.size(); prisoner++)
		{
			int num = prisoner;
			for (int box = 0; box < 50; box++)
			{
				if (boxes[num] == prisoner)
				{
					found++; break;
				}
				else
				{
					num = boxes[num];
				}
			}
		}
		if (found == 100)
		{
			succes++;
		}
	}
	return succes;
}
int main()
{
	setlocale(LC_ALL, "ru");
	cout << "введите N: ";
	int N; cin >> N;
	vector<int>boxes(100);
	int rnd = randPrisoner(N);
	cout << "выборкой случайным образом: " << rnd << '\n';
	int alg = algPrisoners(N);
	cout << "выбор номером в коробке: " << alg;
}

#include <iostream>
#include <queue>
#include <vector>
using namespace std;
#define INF 1024*1024

bool cycle_check(int b[8][8])
{
	int a[8][8];
	for (int i = 0; i < 8; i++)
	{
		for (int j = 0; j < 8; j++)
		{
			a[i][j] = b[i][j];
		}
	}
	int number = 0;
	queue <int>	queue;
	queue.push(number);
	a[0][0] = -1;
	while (!queue.empty())
	{
		number = queue.front();
		queue.pop();
		for (int i = 0; i < 8; i++)
		{
			if (a[number][i] != INF && number != i)
			{
				queue.push(i);
				a[i][number] = INF;
				a[number][i] = INF;
				a[i][i] -= 1;
			}
		}
	}
	bool ans = 1;
	for (int i = 0; i < 8; i++)
	{

		if (a[i][i] != -1)
			if (a[i][i] != 0)
				ans = 0;
	}
	return (ans);
}

void Prim(int b[8][8], int start)
{
	int a[8][8];
	for (int i = 0; i < 8; i++)
	{
		for (int j = 0; j < 8; j++)
		{
			a[i][j] = b[i][j];
		}
	}
	int mask[8][8] = {
				{0,INF,INF,INF,INF,INF,INF,INF},
				{INF,0,INF,INF,INF,INF,INF,INF},
				{INF,INF,0,INF,INF,INF,INF,INF},
				{INF,INF,INF,0,INF,INF,INF,INF},
				{INF,INF,INF,INF,0,INF,INF,INF},
				{INF,INF,INF,INF,INF,0,INF,INF},
				{INF,INF,INF,INF,INF,INF,0,INF},
				{INF,INF,INF,INF,INF,INF,INF,0}

	};
	int min = INF;
	int count = -1;
	int ln = -1;
	a[start][start] = -1;
	for (int m = 0; m < 7; m++)
	{
		for (int i = 0; i < 8; i++)
		{
			if (a[i][i] == -1)
			{
				for (int j = 0; j < 8; j++)
				{
					if (i != j)
					{
						a[j][i] = INF;
					}

				}
			}
		}

		for (int i = 0; i < 8; i++)
		{
			for (int j = 0; j < 8; j++)
			{
				if (a[i][i] == -1)
					if (min > a[i][j] && i != j)
					{
						min = a[i][j];
						count = j;
						ln = i;
					}
			}
		}
		mask[count][ln] = min;
		mask[ln][count] = min;
		min = INF;
		a[count][count] = -1;
	}

	for (int i = 0; i < 8; i++)
	{
		for (int j = 0; j < 8; j++)
		{
			mask[i][j] < 1024 * 1024 ? std::cout << mask[i][j] << '\t' : std::cout << "INF\t";
		}
		std::cout << std::endl;
	}



}
void Crasc(int a[8][8])
{
	int mas[8][8] = {
				{0,INF,INF,INF,INF,INF,INF,INF},
				{INF,0,INF,INF,INF,INF,INF,INF},
				{INF,INF,0,INF,INF,INF,INF,INF},
				{INF,INF,INF,0,INF,INF,INF,INF},
				{INF,INF,INF,INF,0,INF,INF,INF},
				{INF,INF,INF,INF,INF,0,INF,INF},
				{INF,INF,INF,INF,INF,INF,0,INF},
				{INF,INF,INF,INF,INF,INF,INF,0}

	};
	int min = INF;
	int pos1, pos2;
	for (int c = 0; c < 8; c++)
	{
		min = INF;
		for (int i = 0; i < 8; i++)
		{
			for (int j = 0; j < 8; j++)
			{
				if (a[i][j] < min && i != j)
				{
					min = a[i][j];
					pos1 = i;
					pos2 = j;
				}
			}
		}
		mas[pos1][pos2] = min;
		mas[pos2][pos1] = min;
		a[pos2][pos1] = INF;
		a[pos1][pos2] = INF;
		if (cycle_check(mas) == 0)
		{
			mas[pos1][pos2] = INF;
			mas[pos2][pos1] = INF;
			c--;
		}
	}
	for (int i = 0; i < 8; i++)
	{
		for (int j = 0; j < 8; j++)
		{
			mas[i][j] < 1024 * 1024 ? std::cout << mas[i][j] << '\t' : std::cout << "INF\t";
		}
		std::cout << std::endl;
	}

}
int d0[8][8] = {
	{0,   2,   INF, 8,   2,  INF, INF, INF},
	{2,   0,   3,   10,  5,  INF, INF, INF},
	{INF, 3,   0,   INF, 12, INF, INF, 7  },
	{8,   10,  INF, 0,   14, 3,   1,   INF},
	{2,   5,   12,  14,  0,  11,  4,   8  },
	{INF, INF, INF, 3,   11, 0,	  6,   INF},
	{INF, INF, INF, 1,   4,  6,   0,   9},
	{INF, INF, 7,   INF, 8, INF,  9,   0}
};





int main()
{
	setlocale(LC_ALL, "ru");
	int start;
	cout << "введите начальную вершину (1-8): ";
	cin >> start;
	start--;
	cout << "Prim\n";
	Prim(d0, start);
	cout << "\nCrascal\n";
	Crasc(d0);
}
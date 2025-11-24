#include <iostream>
#include <iomanip>
using namespace std;

int main()
{
    setlocale(LC_ALL, "ru");
    const int size = 6;
    int D[size][size] = {
        {0, 28,     21,     59,     12,27},
        {7, 0,      24,     INT_MAX,21,9 },
        {9, 32,     0,      13,     11,INT_MAX},
        {8, INT_MAX,5,      0,      16,INT_MAX},
        {14,13,     15,     10,     0, 22},
        {15,18,     INT_MAX,INT_MAX,6, 0 },
    };
    int S[size][size] = {
        {0,2,3,4,5,6},
        {1,0,3,4,5,6},
        {1,2,0,4,5,6},
        {1,2,3,0,5,6},
        {1,2,3,4,0,6},
        {1,2,3,4,5,0},
    };
    for (int m = 0; m < size; m++)
    {
        for (int i = 0; i < size; i++)
        {
            for (int j = 0; j < size; j++)
            {
                if (D[i][j] > (D[i][m] + D[m][j])
                    && i != j && j != m && i != m)
                {
                    D[i][j] = D[i][m] + D[m][j];
                    S[i][j] = m + 1;
                }
            }
        }
    }
    cout << "Матрица D\n";
    for (int i = 0; i < size; i++)
    {
        for (int j = 0; j < size; j++)
        {
            cout << ' ' << setw(2) << D[i][j] << " |";
        }
        cout << '\n';
    }

    cout << "Матрица S\n";
    for (int i = 0; i < size; i++)
    {
        for (int j = 0; j < size; j++)
        {
            cout << ' ' << setw(2) << S[i][j] << " |";
        }
        cout << '\n';
    }
}
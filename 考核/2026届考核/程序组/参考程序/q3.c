#include <stdio.h>

int diagonalSum(int a[3][3])
{
    int i, sum = 0;

    for (i = 0; i < 3; i++) {
        sum += a[i][i];
    }

    return sum;
}

int main(void)
{
    int a[3][3];
    int i, j;

    for (i = 0; i < 3; i++) {
        for (j = 0; j < 3; j++) {
            scanf("%d", &a[i][j]);
        }
    }

    printf("%d\n", diagonalSum(a));

    return 0;
}

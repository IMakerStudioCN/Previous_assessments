#include <stdio.h>

int partition(int a[], int left, int right) {
    int pivot = a[left];
    int i = left, j = right;

    while (i < j) {
        while (i < j && a[j] >= pivot) j--;
        a[i] = a[j];
        while (i < j && a[i] <= pivot) i++;
        a[j] = a[i];
    }
    a[i] = pivot;

    return i;
}

void quickSort(int a[], int left, int right) {
    if (left >= right) return;

    int p = partition(a, left, right);

    quickSort(a, left, p - 1);
    quickSort(a, p + 1, right);
}

int main(void) {
    int n, i;
    int a[100];

    scanf("%d", &n);
    for (i = 0; i < n; i++) {
        scanf("%d", &a[i]);
    }

    quickSort(a, 0, n - 1);

    for (i = 0; i < n; i++) {
        if (i > 0) printf(" ");
        printf("%d", a[i]);
    }
    printf("\n");

    return 0;
}

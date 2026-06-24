/*// See https://aka.ms/new-console-template for more information
int[, ] matrix =  new int[3,3 ];
int[,] matrix2 =
    {
    { 1 ,2, 3 },
    { 4,5,6},
    {7,8,9}
};
string[,] matrix3 =
{
    {"H", "K", "l"},
    {"G", "A", "D"},
    {"B", "C", "E"}
};
Console.WriteLine("Row: "+matrix.GetLength(0)); // lay theo chieu ngang
Console.WriteLine("Column: "+matrix.GetLength(1)); // lay theo chieu doc
// truy cap 1 phan tu trong mang
Console.WriteLine("Phan tu [0, 0]: "+ matrix[0,0]);
Console.WriteLine("Phan tu [0, 1]: "+ matrix[0,1]);

for (int i = 0; i < matrix2.GetLength(0); i++)
{
    for (int j = 0; j < matrix2.GetLength(1); j++)
    {
        Console.Write(matrix2[i,j] + " ");
    }
    Console.WriteLine();
}

for (int i = 0; i < matrix.GetLength(0); i++)
{
    for (int j = 0; j < matrix.GetLength(1); j++)
    {
        Console.Write($"Nhap gia tri vi tri [{i}, {j}]: ");
        matrix[i, j] = int.Parse(Console.ReadLine());
    }
    Console.WriteLine();
}
for (int i = 0; i < matrix.GetLength(0); i++)
{
    for (int j = 0; j < matrix.GetLength(1); j++)
    {
        Console.Write(matrix[i, j] + " ");
    }
    Console.WriteLine();
}*/

// tinh tong cac phan tu trong ma tran
/*int[,] matrix =
{
    { 1 ,2, 3 },
    { 4,5,6},
    {7,8,9}
};
int tong = 0;
Console.WriteLine("Cac phan tu trong mang: ");
for (int i = 0; i < matrix.GetLength(0); i++)
{
    for (int j = 0; j < matrix.GetLength(1); j++)
    {
        Console.Write(matrix[i, j] + " ");
        tong += matrix[i, j];
    }
    Console.WriteLine();
}
Console.WriteLine($"Tong cac phan tu trong mang la: {tong}");

// Tinh tong 1 hang trong ma tran
int[,] matrix2 =
{
    { 1 ,2, 3 },
    { 4,5,6},
    {7,8,9}
};
int tong1 = 0, tong2 = 0, tong3 = 0;
for (int i = 0; i < matrix.GetLength(0); i++)
{
    tong1 += matrix2[i, 0];
    tong2 += matrix2[i, 1];
    tong3 += matrix2[i, 2];
}
Console.WriteLine($"tong hang 1 trong mang: {tong1}");
Console.WriteLine($"tong hang 2 trong mang la: {tong2}");
Console.WriteLine($"tong hang 3 trong mang la: {tong3}");

// tinh tong 1 cot trong ma tran
int[,] matrix3 =
{
    { 1 ,2, 3 },
    { 4,5,6},
    {7,8,9}
};
int cot = 0;
for (int j = 0; j < matrix3.GetLength(1); j++)
{
    cot+= matrix3[0, j];
}
Console.WriteLine($"cot: {cot}");*/

// tinh tong 1 duong cheo
/*int[,] matrix4 =
{
    { 1 ,2, 3 },
    { 4,5,6},
    {7,8,9}
};
int duongCheo=0;
for (int i = 0; i < matrix4.GetLength(0); i++)
{
    for (int j = 0; j < matrix4.GetLength(1); j++)
    {
        if (i == j)
        {
            duongCheo+=matrix4[i, j];
        }
    }
}
Console.WriteLine($"duong cheo: {duongCheo}");*/

/*
int[,] matrix5 =
{
    { 1 ,2, 3 },
    { 4,5,6},
    {7,8,9}
};

object[] obs = {"GGG", 2, 6.5, true}; // kieu object
double tong = (int)obs[1] + (double)obs[2];
// 1 ban sinh vien ten la nguyen tuan a, 6 mon thi
object[] student = {"Nguyen Van A", 5,6,3,7,5,9};
// mang rang cua
// 555
// 66
// 7777
int[][] arr =
{
    [4, 4, 4], 
    [5, 5],
    [7,7,7,7]
};
Console.WriteLine("s: "+arr[1].Length);
// duyet trong rang cua
for (int i = 0; i < arr.Length; i++)
{
    for (int j = 0; j < arr[i].Length; j++)
    {
        Console.Write(arr[i][j]);
    }
    Console.WriteLine();
}
// mang rang cua: 
// luu so vat pham cua nguoi choi:
string[] names = { "Huy", "Lan" };
string[][] players =
{
    ["Swords", "Mana", "HP"], 
    ["Mana", "HP"]
};*/


// quan ly diem sinh vien bang mang rang cua
// nhap so sinh vien can nhap diem
// tao 1 chuong trinh cho phep nhap ten sinh vien 
// sau do nhap so mon hoc ma sinh vien dang ki, nhap diem cua cac mon hoc sinh dang ki
// Console.WriteLine("Nhap so sinh vien can nhap diem: ");
// int n = int.Parse(Console.ReadLine());
// string[] names = new string[n];
// for (int i = 0; i < n; i++)
// {
//     names[i] = Console.ReadLine();
// }
// 
// Console.WriteLine("Nhap so mon hoc ma sinh vien dang ki: ");
// Console.WriteLine("Nhap diem cua cac mon hoc sinh dang ki");
// int soMonHoc =  int.Parse(Console.ReadLine());
// for (int i = 0; i < soMonHoc; i++)
// {
//     
// }

//bai 1
Console.WriteLine("===Bai 1: Nhap va xuat mang 2 chieu===");
Console.Write("Nhap so dong m1: ");
int m1 = int.Parse(Console.ReadLine());
Console.Write("Nhap so cot n1: ");
int n1 = int.Parse(Console.ReadLine());
int[,] a1 = new int[m1, n1];
for (int i1 = 0; i1 < m1; i1++)
{
    for (int j1 = 0; j1 < n1; j1++)
    {
        Console.Write($"Nhap a1[{i1},{j1}]: ");
        a1[i1, j1] = int.Parse(Console.ReadLine());
    }
}
Console.WriteLine("Mang vua nhap:");
for (int i1 = 0; i1 < m1; i1++)
{
    for (int j1 = 0; j1 < n1; j1++)
    {
        Console.Write(a1[i1, j1] + " ");
    }
    Console.WriteLine();
}

//bai 2
Console.WriteLine("===Bai 2: Tinh tong tat ca phan tu===");
Console.Write("Nhap so dong m2: ");
int m2 = int.Parse(Console.ReadLine());
Console.Write("Nhap so cot n2: ");
int n2 = int.Parse(Console.ReadLine());
int[,] a2 = new int[m2, n2];
int s2 = 0;
for (int i2 = 0; i2 < m2; i2++)
{
    for (int j2 = 0; j2 < n2; j2++)
    {
        Console.Write($"Nhap a2[{i2},{j2}]: ");
        a2[i2, j2] = int.Parse(Console.ReadLine());
        s2 += a2[i2, j2];
    }
}
Console.WriteLine($"Tong = {s2}");

//bai 3
Console.WriteLine("===Bai 3: Dem so phan tu chan===");
Console.Write("Nhap so dong m3: ");
int m3 = int.Parse(Console.ReadLine());
Console.Write("Nhap so cot n3: ");
int n3 = int.Parse(Console.ReadLine());
int[,] a3 = new int[m3, n3];
int c3 = 0;
for (int i3 = 0; i3 < m3; i3++)
{
    for (int j3 = 0; j3 < n3; j3++)
    {
        Console.Write($"Nhap a3[{i3},{j3}]: ");
        a3[i3, j3] = int.Parse(Console.ReadLine());
        if (a3[i3, j3] % 2 == 0)
        {
            c3++;
        }
    }
}
Console.WriteLine($"Ket qua: {c3}");

//bai 4
Console.WriteLine("===Bai 4: Tim phan tu lon nhat===");
Console.Write("Nhap so dong m4: ");
int m4 = int.Parse(Console.ReadLine());
Console.Write("Nhap so cot n4: ");
int n4 = int.Parse(Console.ReadLine());
int[,] a4 = new int[m4, n4];
for (int i4 = 0; i4 < m4; i4++)
{
    for (int j4 = 0; j4 < n4; j4++)
    {
        Console.Write($"Nhap a4[{i4},{j4}]: ");
        a4[i4, j4] = int.Parse(Console.ReadLine());
    }
}
int max4 = a4[0, 0];
for (int i4 = 0; i4 < m4; i4++)
{
    for (int j4 = 0; j4 < n4; j4++)
    {
        if (a4[i4, j4] > max4)
        {
            max4 = a4[i4, j4];
        }
    }
}
Console.WriteLine($"Max = {max4}");

//bai 5
Console.WriteLine("===Bai 5: Tim phan tu nho nhat===");
Console.Write("Nhap so dong m5: ");
int m5 = int.Parse(Console.ReadLine());
Console.Write("Nhap so cot n5: ");
int n5 = int.Parse(Console.ReadLine());
int[,] a5 = new int[m5, n5];
for (int i5 = 0; i5 < m5; i5++)
{
    for (int j5 = 0; j5 < n5; j5++)
    {
        Console.Write($"Nhap a5[{i5},{j5}]: ");
        a5[i5, j5] = int.Parse(Console.ReadLine());
    }
}
int min5 = a5[0, 0];
for (int i5 = 0; i5 < m5; i5++)
{
    for (int j5 = 0; j5 < n5; j5++)
    {
        if (a5[i5, j5] < min5)
        {
            min5 = a5[i5, j5];
        }
    }
}
Console.WriteLine($"Min = {min5}");

//bai 6
Console.WriteLine("===Bai 6: Tinh tong cac so duong===");
Console.Write("Nhap so dong m6: ");
int m6 = int.Parse(Console.ReadLine());
Console.Write("Nhap so cot n6: ");
int n6 = int.Parse(Console.ReadLine());
int[,] a6 = new int[m6, n6];
int s6 = 0;
for (int i6 = 0; i6 < m6; i6++)
{
    for (int j6 = 0; j6 < n6; j6++)
    {
        Console.Write($"Nhap a6[{i6},{j6}]: ");
        a6[i6, j6] = int.Parse(Console.ReadLine());
        if (a6[i6, j6] > 0)
        {
            s6 += a6[i6, j6];
        }
    }
}
Console.WriteLine($"Tong = {s6}");

//bai 7
Console.WriteLine("===Bai 7: Dem so am===");
Console.Write("Nhap so dong m7: ");
int m7 = int.Parse(Console.ReadLine());
Console.Write("Nhap so cot n7: ");
int n7 = int.Parse(Console.ReadLine());
int[,] a7 = new int[m7, n7];
int c7 = 0;
for (int i7 = 0; i7 < m7; i7++)
{
    for (int j7 = 0; j7 < n7; j7++)
    {
        Console.Write($"Nhap a7[{i7},{j7}]: ");
        a7[i7, j7] = int.Parse(Console.ReadLine());
        if (a7[i7, j7] < 0)
        {
            c7++;
        }
    }
}
Console.WriteLine($"So phan tu am: {c7}");

//bai 8
Console.WriteLine("===Bai 8: Tim vi tri phan tu lon nhat===");
Console.Write("Nhap so dong m8: ");
int m8 = int.Parse(Console.ReadLine());
Console.Write("Nhap so cot n8: ");
int n8 = int.Parse(Console.ReadLine());
int[,] a8 = new int[m8, n8];
for (int i8 = 0; i8 < m8; i8++)
{
    for (int j8 = 0; j8 < n8; j8++)
    {
        Console.Write($"Nhap a8[{i8},{j8}]: ");
        a8[i8, j8] = int.Parse(Console.ReadLine());
    }
}
int max8 = a8[0, 0];
int r8 = 0;
int c8 = 0;
for (int i8 = 0; i8 < m8; i8++)
{
    for (int j8 = 0; j8 < n8; j8++)
    {
        if (a8[i8, j8] > max8)
        {
            max8 = a8[i8, j8];
            r8 = i8;
            c8 = j8;
        }
    }
}
Console.WriteLine($"Max = {max8}");
Console.WriteLine($"Dong = {r8}");
Console.WriteLine($"Cot = {c8}");

//bai 9
Console.WriteLine("===Bai 9: Tinh trung binh cong===");
Console.Write("Nhap so dong m9: ");
int m9 = int.Parse(Console.ReadLine());
Console.Write("Nhap so cot n9: ");
int n9 = int.Parse(Console.ReadLine());
int[,] a9 = new int[m9, n9];
double s9 = 0;
for (int i9 = 0; i9 < m9; i9++)
{
    for (int j9 = 0; j9 < n9; j9++)
    {
        Console.Write($"Nhap a9[{i9},{j9}]: ");
        a9[i9, j9] = int.Parse(Console.ReadLine());
        s9 += a9[i9, j9];
    }
}
double avg9 = s9 / (m9 * n9);
Console.WriteLine($"Trung binh cong = {avg9}");

//bai 10
Console.WriteLine("===Bai 10: Dem so chia het cho 3===");
Console.Write("Nhap so dong m10: ");
int m10 = int.Parse(Console.ReadLine());
Console.Write("Nhap so cot n10: ");
int n10 = int.Parse(Console.ReadLine());
int[,] a10 = new int[m10, n10];
int c10 = 0;
for (int i10 = 0; i10 < m10; i10++)
{
    for (int j10 = 0; j10 < n10; j10++)
    {
        Console.Write($"Nhap a10[{i10},{j10}]: ");
        a10[i10, j10] = int.Parse(Console.ReadLine());
        if (a10[i10, j10] % 3 == 0)
        {
            c10++;
        }
    }
}
Console.WriteLine($"So chia het cho 3: {c10}");

//bai 11
Console.WriteLine("===Bai 11: Tinh tong tung hang===");
Console.Write("Nhap so dong m11: ");
int m11 = int.Parse(Console.ReadLine());
Console.Write("Nhap so cot n11: ");
int n11 = int.Parse(Console.ReadLine());
int[,] a11 = new int[m11, n11];
for (int i11 = 0; i11 < m11; i11++)
{
    for (int j11 = 0; j11 < n11; j11++)
    {
        Console.Write($"Nhap a11[{i11},{j11}]: ");
        a11[i11, j11] = int.Parse(Console.ReadLine());
    }
}
for (int i11 = 0; i11 < m11; i11++)
{
    int s11 = 0;
    for (int j11 = 0; j11 < n11; j11++)
    {
        s11 += a11[i11, j11];
    }
    Console.WriteLine($"Hang {i11 + 1} = {s11}");
}

//bai 12
Console.WriteLine("===Bai 12: Tinh tong tung cot===");
Console.Write("Nhap so dong m12: ");
int m12 = int.Parse(Console.ReadLine());
Console.Write("Nhap so cot n12: ");
int n12 = int.Parse(Console.ReadLine());
int[,] a12 = new int[m12, n12];
for (int i12 = 0; i12 < m12; i12++)
{
    for (int j12 = 0; j12 < n12; j12++)
    {
        Console.Write($"Nhap a12[{i12},{j12}]: ");
        a12[i12, j12] = int.Parse(Console.ReadLine());
    }
}
for (int j12 = 0; j12 < n12; j12++)
{
    int s12 = 0;
    for (int i12 = 0; i12 < m12; i12++)
    {
        s12 += a12[i12, j12];
    }
    Console.WriteLine($"Cot {j12 + 1} = {s12}");
}

//bai 13
Console.WriteLine("===Bai 13: Tim hang co tong lon nhat===");
Console.Write("Nhap so dong m13: ");
int m13 = int.Parse(Console.ReadLine());
Console.Write("Nhap so cot n13: ");
int n13 = int.Parse(Console.ReadLine());
int[,] a13 = new int[m13, n13];
for (int i13 = 0; i13 < m13; i13++)
{
    for (int j13 = 0; j13 < n13; j13++)
    {
        Console.Write($"Nhap a13[{i13},{j13}]: ");
        a13[i13, j13] = int.Parse(Console.ReadLine());
    }
}
int idx13 = 0;
int max13 = int.MinValue;
for (int i13 = 0; i13 < m13; i13++)
{
    int s13 = 0;
    for (int j13 = 0; j13 < n13; j13++)
    {
        s13 += a13[i13, j13];
    }
    if (s13 > max13)
    {
        max13 = s13;
        idx13 = i13;
    }
}
Console.WriteLine($"Hang {idx13 + 1} co tong lon nhat = {max13}");

//bai 14
Console.WriteLine("===Bai 14: Tim cot co tong nho nhat===");
Console.Write("Nhap so dong m14: ");
int m14 = int.Parse(Console.ReadLine());
Console.Write("Nhap so cot n14: ");
int n14 = int.Parse(Console.ReadLine());
int[,] a14 = new int[m14, n14];
for (int i14 = 0; i14 < m14; i14++)
{
    for (int j14 = 0; j14 < n14; j14++)
    {
        Console.Write($"Nhap a14[{i14},{j14}]: ");
        a14[i14, j14] = int.Parse(Console.ReadLine());
    }
}
int idx14 = 0;
int min14 = int.MaxValue;
for (int j14 = 0; j14 < n14; j14++)
{
    int s14 = 0;
    for (int i14 = 0; i14 < m14; i14++)
    {
        s14 += a14[i14, j14];
    }
    if (s14 < min14)
    {
        min14 = s14;
        idx14 = j14;
    }
}
Console.WriteLine($"Cot {idx14 + 1} co tong nho nhat = {min14}");

//bai 15
Console.WriteLine("===Bai 15: Tim so lon nhat tren moi hang===");
Console.Write("Nhap so dong m15: ");
int m15 = int.Parse(Console.ReadLine());
Console.Write("Nhap so cot n15: ");
int n15 = int.Parse(Console.ReadLine());
int[,] a15 = new int[m15, n15];
for (int i15 = 0; i15 < m15; i15++)
{
    for (int j15 = 0; j15 < n15; j15++)
    {
        Console.Write($"Nhap a15[{i15},{j15}]: ");
        a15[i15, j15] = int.Parse(Console.ReadLine());
    }
}
for (int i15 = 0; i15 < m15; i15++)
{
    int max15 = a15[i15, 0];
    for (int j15 = 1; j15 < n15; j15++)
    {
        if (a15[i15, j15] > max15)
        {
            max15 = a15[i15, j15];
        }
    }
    Console.WriteLine($"Hang {i15 + 1}: {max15}");
}

//bai 16
Console.WriteLine("===Bai 16: Tinh tong duong cheo chinh===");
Console.Write("Nhap kich thuoc ma tran vuong n16: ");
int n16 = int.Parse(Console.ReadLine());
int[,] a16 = new int[n16, n16];
int s16 = 0;
for (int i16 = 0; i16 < n16; i16++)
{
    for (int j16 = 0; j16 < n16; j16++)
    {
        Console.Write($"Nhap a16[{i16},{j16}]: ");
        a16[i16, j16] = int.Parse(Console.ReadLine());
        if (i16 == j16)
        {
            s16 += a16[i16, j16];
        }
    }
}
Console.WriteLine($"Tong = {s16}");

//bai 17
Console.WriteLine("===Bai 17: Tinh tong duong cheo phu===");
Console.Write("Nhap kich thuoc ma tran vuong n17: ");
int n17 = int.Parse(Console.ReadLine());
int[,] a17 = new int[n17, n17];
int s17 = 0;
for (int i17 = 0; i17 < n17; i17++)
{
    for (int j17 = 0; j17 < n17; j17++)
    {
        Console.Write($"Nhap a17[{i17},{j17}]: ");
        a17[i17, j17] = int.Parse(Console.ReadLine());
        if (i17 + j17 == n17 - 1)
        {
            s17 += a17[i17, j17];
        }
    }
}
Console.WriteLine($"Tong = {s17}");

//bai 18
Console.WriteLine("===Bai 18: Dem so chan tren duong cheo chinh===");
Console.Write("Nhap kich thuoc ma tran vuong n18: ");
int n18 = int.Parse(Console.ReadLine());
int[,] a18 = new int[n18, n18];
int c18 = 0;
for (int i18 = 0; i18 < n18; i18++)
{
    for (int j18 = 0; j18 < n18; j18++)
    {
        Console.Write($"Nhap a18[{i18},{j18}]: ");
        a18[i18, j18] = int.Parse(Console.ReadLine());
        if (i18 == j18 && a18[i18, j18] % 2 == 0)
        {
            c18++;
        }
    }
}
Console.WriteLine($"Ket qua = {c18}");

//bai 19
Console.WriteLine("===Bai 19: Tim phan tu lon thu hai===");
Console.Write("Nhap so dong m19: ");
int m19 = int.Parse(Console.ReadLine());
Console.Write("Nhap so cot n19: ");
int n19 = int.Parse(Console.ReadLine());
int[,] a19 = new int[m19, n19];
for (int i19 = 0; i19 < m19; i19++)
{
    for (int j19 = 0; j19 < n19; j19++)
    {
        Console.Write($"Nhap a19[{i19},{j19}]: ");
        a19[i19, j19] = int.Parse(Console.ReadLine());
    }
}
int max1_19 = int.MinValue;
int max2_19 = int.MinValue;
for (int i19 = 0; i19 < m19; i19++)
{
    for (int j19 = 0; j19 < n19; j19++)
    {
        int val19 = a19[i19, j19];
        if (val19 > max1_19)
        {
            max2_19 = max1_19;
            max1_19 = val19;
        }
        else if (val19 > max2_19 && val19 < max1_19)
        {
            max2_19 = val19;
        }
    }
}
if (max2_19 == int.MinValue)
{
    Console.WriteLine("Khong co phan tu lon thu hai");
}
else
{
    Console.WriteLine($"Ket qua = {max2_19}");
}

//bai 20
Console.WriteLine("===Bai 20: Ma tran co vua===");
Console.Write("Nhap n20: ");
int n20 = int.Parse(Console.ReadLine());
int[,] a20 = new int[n20, n20];
for (int i20 = 0; i20 < n20; i20++)
{
    for (int j20 = 0; j20 < n20; j20++)
    {
        if ((i20 + j20) % 2 == 0)
        {
            a20[i20, j20] = 1;
        }
        else
        {
            a20[i20, j20] = 0;
        }
    }
}
for (int i20 = 0; i20 < n20; i20++)
{
    for (int j20 = 0; j20 < n20; j20++)
    {
        Console.Write(a20[i20, j20] + " ");
    }
    Console.WriteLine();
}

//bai 21
Console.WriteLine("===Bai 21: Quan ly diem hoc sinh===");
Console.Write("Nhap so hoc sinh: ");
int h21 = int.Parse(Console.ReadLine());
Console.Write("Nhap so mon hoc: ");
int s21 = int.Parse(Console.ReadLine());
double[,] a21 = new double[h21, s21];
for (int i21 = 0; i21 < h21; i21++)
{
    for (int j21 = 0; j21 < s21; j21++)
    {
        Console.Write($"Nhap diem hoc sinh {i21 + 1}, mon {j21 + 1}: ");
        a21[i21, j21] = double.Parse(Console.ReadLine());
    }
}
Console.WriteLine("Bang diem:");
for (int i21 = 0; i21 < h21; i21++)
{
    for (int j21 = 0; j21 < s21; j21++)
    {
        Console.Write(a21[i21, j21] + "\t");
    }
    Console.WriteLine();
}
double maxAvg21 = -1;
int bestStudent21 = 0;
for (int i21 = 0; i21 < h21; i21++)
{
    double sum21 = 0;
    for (int j21 = 0; j21 < s21; j21++)
    {
        sum21 += a21[i21, j21];
    }
    double avg21 = sum21 / s21;
    Console.WriteLine($"Diem trung binh hoc sinh {i21 + 1} = {avg21:F2}");
    if (avg21 > maxAvg21)
    {
        maxAvg21 = avg21;
        bestStudent21 = i21;
    }
}
Console.WriteLine($"Hoc sinh co diem trung binh cao nhat: Hoc sinh {bestStudent21 + 1} ({maxAvg21:F2})");
int count8_21 = 0;
double maxScore21 = a21[0, 0];
for (int i21 = 0; i21 < h21; i21++)
{
    for (int j21 = 0; j21 < s21; j21++)
    {
        if (a21[i21, j21] >= 8)
        {
            count8_21++;
        }
        if (a21[i21, j21] > maxScore21)
        {
            maxScore21 = a21[i21, j21];
        }
    }
}
Console.WriteLine($"So diem dat tu 8 tro len: {count8_21}");
Console.WriteLine($"Diem cao nhat toan lop: {maxScore21}");
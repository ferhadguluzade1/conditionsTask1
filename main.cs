using System;
int a=0;
int b=1;
int n=10;
for(int i=2;i<=n;i++){
	b=b+a;
	a=b-a;
}
Console.WriteLine(b);

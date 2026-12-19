clc; clear; close all;

t0 = 0;
tf = 5;
x0 = 1;
steps = [0.1, 0.2, 0.05];
dxdt = @(t, x) 0.5*sin(5*t) - 0.1*x;

[t_ode, x_ode] = ode23(dxdt, [t0 tf], x0);
figure;
hold on; grid on;

plot(t_ode, x_ode, 'k', 'LineWidth', 2, 'DisplayName', 'Matlab ode23');

colors = ['r', 'b', 'g'];
lines = {'--', ':', '-.'};

for i = 1:length(steps)
    h = steps(i);
    t_euler = t0:h:tf;
    N = length(t_euler);
    
    x_euler = zeros(1, N);
    x_euler(1) = x0;
   
    for k = 1:N-1
        f_val = dxdt(t_euler(k), x_euler(k));
        x_euler(k+1) = x_euler(k) + h * f_val;
    end
    plot(t_euler, x_euler, [colors(i) lines{i}], 'LineWidth', 1.5, ...
         'DisplayName', ['Euler h = ' num2str(h)]);
end
title('Сравнение метода Эйлера и ode23 (Модель 1)');
xlabel('Время t, с');
ylabel('Выход x(t)');
legend('Location', 'best');
hold off;


%4
f = @(t, x) 0.5*sin(5*t) - 0.1*x;
h_values = [0.1, 0.2, 0.05];
fprintf('%-10s %-20s\n','Шаг h', 'Ошибка e');
for i = 1:length(h_values)
    h = h_values(i);
    t = t0:h:tf;
    N = length(t);
    x_euler = zeros(1, N);
    x_euler(1) = x0;
    for k = 1:N-1
        x_euler(k+1) = x_euler(k) + h *f(x_euler(k), t(k));
    end
    x_exact = 1.09996*exp(0.1*t) - 0.002*sin(5*t) - 0.09996*cos(5*t);
    
    e = sum(abs(x_exact - x_euler));
    fprintf('%-10.3f %-20.6f\n', h, e);
end
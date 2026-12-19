% Решение задачи Целевого программирования в MATLAB (ИСПРАВЛЕНО)
clear; clc; close all;

% 1. Определение границ для графиков
x = 0:1:40;
y1 = 30 - x;          % Ресурс (x + y <= 30)
y2 = (450 - 10*x)/20; % Цель 1 (10x + 20y >= 450)
y3 = 10 + 0*x;        % Цель 2 (y <= 10)

% --- ГРАФИК ДО СОГЛАСОВАНИЯ ---
figure('Name', 'Целевое программирование', 'Position', [100, 100, 1100, 500]);

subplot(1, 2, 1);
hold on; grid on;
% Рисуем область ресурсов
fill([0 0 30], [0 30 0], [0.8 0.9 1], 'DisplayName', 'Ресурс (x+y <= 30)');
% Рисуем линии целей
plot(x, y2, 'r', 'LineWidth', 2, 'DisplayName', 'Цель 1 (>=450)');
plot(x, y3, 'g', 'LineWidth', 2, 'DisplayName', 'Цель 2 (<=10)');
axis([0 40 0 40]);
title('1. ДО: ОДР пуста (конфликт)');
xlabel('x'); ylabel('y');
legend('Location', 'northeast');

% --- РЕШЕНИЕ ЦЕЛЕВОГО ПРОГРАММИРОВАНИЯ ---
% Вектор решения: [x; y; d1_minus; d1_plus; d2_minus; d2_plus]
% Минимизируем Z = 1*d1_minus + 1*d2_plus
f_obj = [0; 0; 1; 0; 0; 1]; 

% Жесткое ограничение: 10x + 10y <= 300
A = [10, 10, 0, 0, 0, 0];
b = 300;

% Целевые уравнения (Aeq * sol = beq):
% 1. 10x + 20y + d1_minus - d1_plus = 450
% 2. 0x + 1y + d2_minus - d2_plus = 10
Aeq = [10, 20, 1, -1, 0, 0;
        0,  1, 0,  0, 1, -1];
beq = [450; 10];

lb = zeros(6, 1); % Все переменные >= 0
ub = [];          % ОПРЕДЕЛЯЕМ ПЕРЕМЕННУЮ
x0 = [];          % ОПРЕДЕЛЯЕМ ПЕРЕМЕННУЮ

options = optimoptions('linprog','Display','none');

% Запуск решателя
[sol, z_val] = linprog(f_obj, A, b, Aeq, beq, lb, ub, x0, options);

if ~isempty(sol)
    x_opt = sol(1);
    y_opt = sol(2);

    % --- ГРАФИК ПОСЛЕ СОГЛАСОВАНИЯ ---
    subplot(1, 2, 2);
    hold on; grid on;
    % Ресурсная область
    fill([0 0 30], [0 30 0], [0.9 0.9 0.9], 'DisplayName', 'Ресурс');
    % Пунктирные линии целей
    plot(x, y2, 'r--', 'LineWidth', 1, 'HandleVisibility', 'off');
    plot(x, y3, 'g--', 'LineWidth', 1, 'HandleVisibility', 'off');

    % Отмечаем найденную компромиссную точку
    plot(x_opt, y_opt, 'ko', 'MarkerFaceColor', 'k', 'MarkerSize', 8, 'DisplayName', 'Решение ЦП');
    text(x_opt+1, y_opt+1, sprintf('Opt: (%.1f, %.1f)', x_opt, y_opt), 'FontWeight', 'bold');

    % Рисуем линию отклонения (визуально до цели 1)
    plot([x_opt, x_opt], [y_opt, (450-10*x_opt)/20], 'r:', 'LineWidth', 2, 'DisplayName', 'Отклонение d1-');

    title(['2. ПОСЛЕ: Компромисс найден (Z = ', num2str(z_val), ')']);
    xlabel('x'); ylabel('y');
    axis([0 40 0 40]);
    legend('Location', 'northeast');

    % Вывод в консоль
    fprintf('--- РЕЗУЛЬТАТЫ СОГЛАСОВАНИЯ ---\n');
    fprintf('Оптимальное x = %.2f\n', x_opt);
    fprintf('Оптимальное y = %.2f\n', y_opt);
    fprintf('Недобор по выручке (d1_minus) = %.2f\n', sol(3));
    fprintf('Перебор по лимиту y (d2_plus) = %.2f\n', sol(6));
    fprintf('Минимальный суммарный штраф Z = %.2f\n', z_val);
else
    disp('Решение не найдено');
end
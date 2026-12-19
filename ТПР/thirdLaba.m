clear; clc;

% Вершины в пространстве решений Gx
X1 = [0, 45.21, 112.96, 135.59, 339.15, 0];
X2 = [0, 45.21, 0,      135.59, 0,      0];
X3 = [0, 0,     112.96, 0,      0,      0];

% Вершины в пространстве критериев Gf
F1 = 10000*X1 + 12000*X2 + 15000*X3;
F2 = 12000*X2 + 15000*X3;

% Идеальная точка
f1_star = 3391521;
f2_star = 1694400;

% Компромиссное решение (метод идеальной точки)
f1_comp = 2991320;
f2_comp = 1593866;

figure('Position', [100, 100, 1100, 500]);

%% --- График 1: Область допустимых решений Gx ---
subplot(1, 2, 1);
fill(X1, X2, [0.8 0.9 1], 'EdgeColor', 'b', 'LineWidth', 2);
hold on; grid on;
plot(X1, X2, 'ro', 'MarkerFaceColor', 'r', 'MarkerSize', 7);
xlabel('x_1 (домики на 1 семью)');
ylabel('x_2 (домики на 2 семьи)');
title('Область допустимых решений G_x');
labels_x = {'A','B','C(x_3)','D','E'};
offsets = [0.02, 0.02, 0.02, 0.02, 0.02];
for i = 1:5
    text(X1(i)+3, X2(i)+1, labels_x{i}, 'FontSize', 9, 'FontWeight', 'bold', 'Color', 'b');
end

%% --- График 2: Пространство критериев Gf ---
subplot(1, 2, 2);
fill(F1, F2, [0.9 1 0.9], 'EdgeColor', 'g', 'LineWidth', 2);
hold on; grid on;

% Множество Парето — отрезок C* -> D* -> E*
pareto_F1 = [F1(3), F1(4), F1(5)];
pareto_F2 = [F2(3), F2(4), F2(5)];
plot(pareto_F1, pareto_F2, 'r-', 'LineWidth', 4, 'DisplayName', 'Множество Парето');

% Все вершины
plot(F1(1:5), F2(1:5), 'ko', 'MarkerFaceColor', 'k', 'MarkerSize', 6);

% Идеальная точка M*
plot(f1_star, f2_star, 'p', 'MarkerSize', 14, 'MarkerFaceColor', 'y', ...
    'MarkerEdgeColor', 'k', 'DisplayName', 'Идеальная точка M*');

% Компромисс
plot(f1_comp, f2_comp, 'd', 'MarkerSize', 10, 'MarkerFaceColor', 'r', ...
    'MarkerEdgeColor', 'k', 'DisplayName', 'Компромисс');

% Линия от компромисса до M*
plot([f1_comp, f1_star], [f2_comp, f2_star], 'k--', 'LineWidth', 1.2);

xlabel('F_1 — Суммарная прибыль ($)');
ylabel('F_2 — Прибыль от 2-3 сем. домиков ($)');
title('Пространство критериев G_f');
legend('Область G_f', 'Множество Парето', 'Идеальная точка M*', ...
       'Компромисс', 'Location', 'southoutside');

labels_f = {'A*','B*','C*','D*','E*'};
for i = 1:5
    text(F1(i)+30000, F2(i)+25000, labels_f{i}, 'FontSize', 9, 'FontWeight', 'bold');
end
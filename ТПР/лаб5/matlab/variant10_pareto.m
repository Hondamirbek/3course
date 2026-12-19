function laba5_variant10()
    % Очистка окружения
    clear; clc; close all;
    
    % Параметры области D для Варианта 10
    a1_lim = [-3, 3]; 
    a2_lim = [-2, 4];
    
    % Цвета (RGB)
    colorF1 = [0 0.5 0];          % Темно-зеленый
    colorF2 = [1 0.5 0];          % Оранжевый
    colorPareto = [0.5 0 0.5];    % Фиолетовый (для линии)
    
    %% 1. ПОСТРОЕНИЕ ПРОСТРАНСТВА РЕШЕНИЙ (ТОЛЬКО ИЗОЛИНИИ)
    [A1, A2] = meshgrid(linspace(a1_lim(1), a1_lim(2), 400), ...
                        linspace(a2_lim(1), a2_lim(2), 400));
    Z1 = A1.^2 + 4.*(A2 - 3).^2;
    Z2 = 4.*A1.^2 + A2.^2;

    figure('Color', 'w', 'Name', 'Пространство решений (Раздел 2a)', 'Position', [50, 100, 600, 600]);
    hold on;
    contour(A1, A2, Z1, 20, 'Color', colorF1); % Линии уровня Ф1
    contour(A1, A2, Z2, 20, 'Color', colorF2); % Линии уровня Ф2
    % Точки минимумов
    plot(0, 3, 'o', 'MarkerFaceColor', colorF1, 'MarkerEdgeColor', 'k', 'MarkerSize', 10); 
    plot(0, 0, 'o', 'MarkerFaceColor', colorF2, 'MarkerEdgeColor', 'k', 'MarkerSize', 10); 
    xlim(a1_lim); ylim(a2_lim);
    xlabel('\alpha_1'); ylabel('\alpha_2');
    title('Пространство решении');
    grid on; hold off;

    %% 2. АНАЛИТИЧЕСКИЕ ГРАФИКИ (ПРОСТРАНСТВО ПАРАМЕТРОВ И КРИТЕРИЕВ)
    figure('Color', 'w', 'Name', 'Аналитическое решение', 'Position', [150, 150, 1100, 500]);
    
    % Лево: Пространство параметров с линией Парето
    subplot(1, 2, 1); hold on;
    contour(A1, A2, Z1, 20, 'Color', colorF1);
    contour(A1, A2, Z2, 20, 'Color', colorF2);
    % Аналитическая кривая (отрезок)
    a1_an = zeros(1, 100);
    a2_an = linspace(0, 3, 100);
    plot(a1_an, a2_an, 'Color', colorPareto, 'LineWidth', 4); 
    plot(0, 3, 'o', 'MarkerFaceColor', colorF1, 'MarkerSize', 8);
    plot(0, 0, 'o', 'MarkerFaceColor', colorF2, 'MarkerSize', 8);
    xlim(a1_lim); ylim(a2_lim); xlabel('\alpha_1'); ylabel('\alpha_2');
    title('Пространство параметров (Кривая Парето)'); grid on;

    % Право: Пространство критериев
    subplot(1, 2, 2);
    f1_an = a1_an.^2 + 4.*(a2_an - 3).^2;
    f2_an = 4.*a1_an.^2 + a2_an.^2;
    plot(f1_an, f2_an, 'Color', colorPareto, 'LineWidth', 4);
    xlabel('\Phi_1'); ylabel('\Phi_2');
    title('Пространство критериев (Фронт Парето)'); grid on;

    %% 3. ЧИСЛЕННЫЕ МЕТОДЫ (РЕШЕТКА И СОБОЛЬ)
    N_values = [2000, 4000, 6000];
    
    for n = N_values
        % КУБИЧЕСКАЯ РЕШЕТКА
        m = floor(sqrt(n));
        [g1, g2] = meshgrid(linspace(a1_lim(1), a1_lim(2), m), linspace(a2_lim(1), a2_lim(2), m));
        pts_g = [g1(:), g2(:)];
        scr_g = [pts_g(:,1).^2 + 4.*(pts_g(:,2)-3).^2, 4.*pts_g(:,1).^2 + pts_g(:,2).^2];
        idx_g = find_pareto_indices(scr_g);

        % СОБОЛЬ (ЛП-tau)
        p = sobolset(2, 'Skip', 1); 
        s_raw = net(p, n);
        pts_s = [a1_lim(1) + 6*s_raw(:,1), a2_lim(1) + 6*s_raw(:,2)];
        scr_s = [pts_s(:,1).^2 + 4.*(pts_s(:,2)-3).^2, 4.*pts_s(:,1).^2 + pts_s(:,2).^2];
        idx_s = find_pareto_indices(scr_s);

        % Визуализация для каждого N
        figure('Name', ['Сравнение при N = ' num2str(n)], 'Color', 'w', 'Position', [200, 200, 1000, 800]);
        
        % Решетка: Параметры
        subplot(2,2,1); hold on;
        plot(pts_g(:,1), pts_g(:,2), '.', 'Color', [0.9 0.9 0.9]);
        plot(pts_g(idx_g,1), pts_g(idx_g,2), 'r.', 'MarkerSize', 10);
        plot(a1_an, a2_an, 'Color', colorPareto, 'LineWidth', 2);
        title(['Решетка: Параметры (N=' num2str(size(pts_g,1)) ')']); grid on;

        % Решетка: Критерии
        subplot(2,2,2); hold on;
        plot(scr_g(:,1), scr_g(:,2), '.', 'Color', [0.9 0.9 0.9]);
        plot(scr_g(idx_g,1), scr_g(idx_g,2), 'r.', 'MarkerSize', 10);
        plot(f1_an, f2_an, 'Color', colorPareto, 'LineWidth', 2);
        title('Решетка: Критерии'); grid on;

        % Соболь: Параметры
        subplot(2,2,3); hold on;
        plot(pts_s(:,1), pts_s(:,2), '.', 'Color', [0.9 0.9 0.9]);
        plot(pts_s(idx_s,1), pts_s(idx_s,2), 'b.', 'MarkerSize', 10);
        plot(a1_an, a2_an, 'Color', colorPareto, 'LineWidth', 2);
        title(['ЛП-\tau (Соболь): Параметры (N=' num2str(n) ')']); grid on;

        % Соболь: Критерии
        subplot(2,2,4); hold on;
        plot(scr_s(:,1), scr_s(:,2), '.', 'Color', [0.9 0.9 0.9]);
        plot(scr_s(idx_s,1), scr_s(idx_s,2), 'b.', 'MarkerSize', 10);
        plot(f1_an, f2_an, 'Color', colorPareto, 'LineWidth', 2);
        title('ЛП-\tau (Соболь): Критерии'); grid on;
    end
end

% ФУНКЦИЯ ФИЛЬТРАЦИИ ПАРЕТО
function idx = find_pareto_indices(scores)
    [sorted, s_idx] = sortrows(scores, 1);
    n = size(scores, 1);
    keep = false(n, 1);
    min_val = inf;
    for i = 1:n
        if sorted(i, 2) < min_val
            keep(i) = true;
            min_val = sorted(i, 2);
        end
    end
    idx = s_idx(keep);
end